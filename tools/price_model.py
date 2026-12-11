"""Estimate the price of warships that have no sourced price.

    python tools/price_model.py            pick, test and apply the model
    python tools/price_model.py --cv       only the cross-validation, without touching the holdout

Reads tools/research/data/price-model-training.csv (real prices), price-model-holdout.txt (classes kept back for the
test), the other-*.json research files in the same folder, tools/costs.csv and the game's unit files.
Writes tools/research/price-estimates.csv and, for every ship not yet in the shop, price-pass.csv. tools/research/price-model.md explains the method.
"""
import csv
import fnmatch
import json
import sys
from pathlib import Path

import numpy as np
from scipy import stats

sys.path.insert(0, str(Path(__file__).resolve().parent))
import catalogue as cat

RESEARCH = Path(__file__).resolve().parent / "research"
DATA = RESEARCH / "data"
JSONS = ["other-us-uk", "other-ussr", "other-europe", "other-asia"]

# Crew of the training ships that have no game file, from the en.wikipedia page named in the training file.
CREW = {"Leopard": 205, "Tribal": 253, "Dreadnought": 113, "Resolution": 143, "Whiskey": 52, "Riga": 175, "Skoryy": 286,
        "Polnocny": 41}

# The candidate models, simplest first. Each adds to the one above.
BASE = ["tonnes", "year"]
CANDIDATES = [
    ("tonnage", ["tonnes"]),
    ("tonnage, year", BASE),
    ("+ kind", BASE + ["submarine", "nuclear", "support"]),
    ("+ east", BASE + ["submarine", "nuclear", "support", "east"]),
    ("+ air defence", BASE + ["submarine", "nuclear", "support", "east", "air_defence"]),
    ("+ speed", BASE + ["submarine", "nuclear", "support", "east", "air_defence", "knots"]),
    ("+ weapon cost", BASE + ["submarine", "nuclear", "support", "east", "air_defence", "armament"]),
    ("+ crew", BASE + ["submarine", "nuclear", "support", "east", "air_defence", "crew"]),
    ("+ carrier", BASE + ["submarine", "nuclear", "support", "east", "air_defence", "carrier"]),
    ("+ east by year", BASE + ["submarine", "nuclear", "support", "east", "air_defence", "east_year"]),
    ("kind, country", BASE + ["submarine", "nuclear", "support", "country"]),
    ("kind, country, air defence", BASE + ["submarine", "nuclear", "support", "air_defence", "country"]),
    ("kind, country, air defence, size squared", BASE + ["submarine", "nuclear", "support", "air_defence", "country", "size2"]),
]
SHRINK = [0.0, 1.0, 3.0]          # how hard to pull every effect but tonnage and year towards zero
COUNTRIES = ["USA", "UK", "Japan", "USSR", "China"]


def read_csv(path):
    with open(path, encoding="utf-8", newline="") as f:
        return list(csv.DictReader(line for line in f if not line.startswith("#")))


def load_research():
    units, weapons = {}, []
    for name in JSONS:
        d = json.loads((DATA / f"{name}.json").read_text(encoding="utf-8"))
        weapons += [(p, cat.today(*v[:3])) for p, v in d.get("_weapons", {}).items()]
        units.update({k: v for k, v in d.items() if not k.startswith("_")})
    return units, weapons


UNITS, EXTRA_WEAPONS = load_research()
WEAPONS = cat.read_costs()[1] + EXTRA_WEAPONS
CREWS = {r["key"]: r["crew"] for r in cat.read_rows("items.csv")}


# Shoulder-fired missiles, which are not counted as air defence.
SHOULDER = {"wp_sa-n-5"}


def num(text):
    return float(str(text).split("//")[0].split()[0])


def game_facts(key):
    """Size, speed, missiles and weapon cost of a ship, from the game's own file."""
    sections = cat.unit_ini(key)[1]
    rounds = cat.rounds(sections)
    air = 0
    for ammo in rounds:
        if ammo not in SHOULDER and cat.weapon_class(ammo, False)[0] == "antiair" and cat.ammo_type(ammo) == "Missile":
            air = max(air, 2 if cat.weapon_range_km(ammo) >= 20 else 1)
    cost = sum(n * (cat.weapon_price(a, WEAPONS) or 0) for a, n in rounds.items())
    radars = sum(1 for n, s in sections.items() if n.startswith("SensorSystem") and s.get("Type") == "Radar")
    crew = UNITS.get(key, {}).get("crew") or CREWS.get(key)
    return dict(tonnes=num(sections["Physics"]["Displacement"]), knots=num(sections["Physics"]["MaxForwardVelocity"]),
                air_defence=air, armament=cost, radars=radars, crew=float(crew) if crew else np.nan)


def ship(key, group, side, country, nuclear, carrier, year, facts):
    return dict(key=key, group=group, side=side, country=country, nuclear=nuclear, carrier=carrier, year=year, **facts)


def features(s, names):
    """One row of the regression. Sizes, speeds and costs go in as logarithms."""
    v = {"tonnes": np.log(s["tonnes"]), "year": (s["year"] - 1968) / 10,
         "submarine": s["group"] == "submarine", "support": s["group"] == "support", "east": s["side"] == "east",
         "nuclear": s["nuclear"], "carrier": s["carrier"], "air_defence": s["air_defence"], "radars": s.get("radars"),
         "knots": np.log(s["knots"] / 28), "armament": np.log1p(s["armament"]), "crew": np.log(s["crew"]),
         "size2": (np.log(s["tonnes"]) - 8) ** 2 / 4, "east_year": (s["side"] == "east") * (s["year"] - 1968) / 10}
    row = [1.0]
    for n in names:
        row += [float(s["country"] == c) for c in COUNTRIES] if n == "country" else [float(v[n])]
    return row


class Model:
    """A regression on log price. Every class counts once, however many rows it has."""

    def __init__(self, names, shrink):
        self.names, self.shrink = names, shrink

    def fit(self, rows):
        x = np.array([features(r, self.names) for r in rows])
        y = np.array([r["logprice"] for r in rows])
        w = weights(rows)
        free = 1 + sum(n in BASE for n in self.names)
        penalty = np.diag([0.0] * free + [self.shrink] * (x.shape[1] - free))
        a = x.T @ (w[:, None] * x) + penalty
        self.inverse = np.linalg.pinv(a)
        self.beta = self.inverse @ x.T @ (w * y)
        return self

    def predict(self, rows):
        return np.array([features(r, self.names) for r in rows]) @ self.beta

    def leverage(self, rows):
        x = np.array([features(r, self.names) for r in rows])
        return np.einsum("ij,jk,ik->i", x, self.inverse, x)


class PerTonne:
    """Baseline: the median price per tonne of the same kind of ship."""

    def fit(self, rows):
        seen = {}
        for r in rows:
            seen.setdefault(self.kind(r), {}).setdefault(r["class"], []).append(r["logprice"] - np.log(r["tonnes"]))
        self.rate = {k: np.median([np.mean(v) for v in d.values()]) for k, d in seen.items()}
        return self

    @staticmethod
    def kind(r):
        return r["group"] + (" nuclear" if r["group"] == "submarine" and r["nuclear"] else "")

    def predict(self, rows):
        return np.array([self.rate[self.kind(r)] + np.log(r["tonnes"]) for r in rows])


def weights(rows):
    names = [r["class"] for r in rows]
    return np.array([1 / names.count(n) for n in names])


def by_class(rows, errors):
    """The mean log error of each class."""
    out = {}
    for r, e in zip(rows, errors):
        out.setdefault(r["class"], []).append(e)
    return {c: float(np.mean(e)) for c, e in out.items()}


def cross_validate(make, rows):
    """Leave each class out in turn and guess it from the rest."""
    out = {}
    for c in dict.fromkeys(r["class"] for r in rows):
        rest, left = [r for r in rows if r["class"] != c], [r for r in rows if r["class"] == c]
        out.update(by_class(left, make().fit(rest).predict(left) - [r["logprice"] for r in left]))
    return out


def score(errors):
    e = np.abs(list(errors.values()))
    return dict(n=len(e), median_miss=float(np.exp(np.median(e)) - 1), within_1_5=float(np.mean(e <= np.log(1.5))),
                within_2=float(np.mean(e <= np.log(2))), rmse=float(np.sqrt(np.mean(e ** 2))))


def show(label, errors):
    s = score(errors)
    print(f"{label:34s} n={s['n']:3d}  median miss {s['median_miss']:5.0%}  within 1.5x {s['within_1_5']:4.0%}  "
          f"within 2x {s['within_2']:4.0%}  rms log {s['rmse']:.3f}")


def training():
    rows = []
    for r in read_csv(DATA / "price-model-training.csv"):
        if r["key"]:
            facts = game_facts(r["key"])
        else:
            facts = dict(tonnes=float(r["tonnes"]), knots=float(r["knots"]), air_defence=int(r["air_defence"]), armament=0.0,
                         radars=np.nan, crew=CREW[r["class"]])
        s = ship(r["key"], r["group"], r["side"], r["country"], int(r["nuclear"]), int(r["carrier"]), int(r["year"]), facts)
        s["class"], s["source"] = r["class"], r["source"]
        s["price"] = cat.today(float(r["amount"]), r["currency"], int(r["year"]))
        s["logprice"] = np.log(s["price"])
        rows.append(s)
    return rows


def choose(rows):
    """The model with the lowest cross-validated error, or a simpler one within 3% of it."""
    tried = []
    print("Cross-validation on the training classes (holdout not used)")
    show("baseline: median per tonne", cross_validate(PerTonne, rows))
    for name, names in CANDIDATES:
        if any(np.isnan(r.get(n, 0)) for r in rows for n in names if n in ("crew", "radars")):
            print(f"{name}: skipped, missing data:", [r["key"] for r in rows if np.isnan(r["crew"])])
            continue
        for shrink in ([0.0] if len(names) <= 2 else SHRINK):
            e = cross_validate(lambda: Model(names, shrink), rows)
            show(f"{name}, shrink {shrink:g}", e)
            tried.append((score(e)["rmse"], len(names), name, names, shrink, e))
    best = min(t[0] for t in tried)
    return min((t for t in tried if t[0] <= best * 1.03), key=lambda t: (t[1], t[0]))


def main():
    rows = training()
    held = {l.strip() for l in (DATA / "price-model-holdout.txt").read_text(encoding="utf-8").splitlines() if l[:1] != "#"} - {""}
    train, test = [r for r in rows if r["class"] not in held], [r for r in rows if r["class"] in held]
    if "--facts" in sys.argv:
        for r in rows:
            print(r["class"], r["key"], r["tonnes"], r["knots"], r["air_defence"], round(r["armament"], 1), r["crew"], round(r["price"]))
    _, _, name, names, shrink, cv = choose(train)
    print(f"\nChosen: {name}, shrink {shrink:g}")
    for c, e in sorted(cv.items(), key=lambda t: -abs(t[1]))[:14]:
        print(f"   {c:26s} estimate / price = {np.exp(e):.2f}")
    if "--cv" in sys.argv:
        return

    sides = {r["class"]: r["side"] for r in train}
    for side in ("west", "east"):
        show(f"cross-validation: {side}", {c: e for c, e in cv.items() if sides[c] == side})
    export = {r["class"] for r in train if r["side"] == "east" and "CIA export" in r["source"]}
    for label, pick in (("Soviet export prices in dollars", export), ("Soviet and Chinese home prices",
                        {c for c in cv if sides[c] == "east"} - export)):
        print(f"{label}: mean estimate / price = {np.exp(np.mean([cv[c] for c in pick])):.2f} over {len(pick)} classes")

    # The half-width of the 80% range, from the cross-validation errors. It widens for ships unlike the training ships.
    model = Model(names, shrink).fit(train)
    typical = np.sqrt(1 + np.median(model.leverage(train)))
    spread = np.quantile(np.abs(list(cv.values())), 0.8) / typical

    print(f"\nHoldout. 80% range: divide or multiply by about {np.exp(spread * typical):.2f}")
    parts = [("all", lambda r: True), ("western", lambda r: r["side"] == "west"),
             ("soviet", lambda r: r["side"] == "east"), ("ships", lambda r: r["group"] != "submarine"),
             ("submarines", lambda r: r["group"] == "submarine")]
    makers = [("model", lambda: Model(names, shrink)), ("median per tonne", PerTonne),
              ("tonnage alone", lambda: Model(["tonnes"], 0.0))]
    for maker_name, make in makers:
        m = make().fit(train)
        for label, test_part in parts:
            sub = [r for r in test if test_part(r)]
            show(f"{maker_name}: {label}", by_class(sub, m.predict(sub) - [r["logprice"] for r in sub]))
    errors = model.predict(test) - np.array([r["logprice"] for r in test])
    wide = spread * np.sqrt(1 + model.leverage(test))
    inside = by_class(test, (np.abs(errors) <= wide).astype(float))
    print(f"80% range held the price for {np.mean(list(inside.values())):.0%} of holdout classes")
    for c, e in sorted(by_class(test, errors).items(), key=lambda t: -abs(t[1])):
        print(f"   {c:26s} estimate / price = {np.exp(e):.2f}")

    # The estimates use the same model, fitted to every class with a real price.
    final = Model(names, shrink).fit(rows)
    print("\nFitted effects:", {n: round(float(b), 2) for n, b in
          zip(["constant"] + [m for n in names for m in (COUNTRIES if n == "country" else [n])], final.beta)})
    write_estimates(final, spread, rows)
    write_pass(names, shrink, spread, rows)
    check_existing(final, names, shrink, rows)


# Units whose guessed price is for a second-hand ship or a conversion. The model prices new ships, so it does not apply.
NOT_NEW = {"usn_ss_balao_guppy_ii", "usn_avp_barnegat", "usn_avp_barnegat_mod", "usn_clg_oklahoma_city", "usn_dd_gearing",
           "usn_dd_gearing_fram2_mod", "usn_lsm_lsm1", "ara_ss_santa_fe", "rocn_ss_hai_shih"}
# Ships built in the Second World War. The research gives pre-war prices, so they are priced as built in this year.
WARTIME = {"rn_dd_battle": 1945, "rn_dd_c-class": 1945, "rn_dd_z-class": 1945}
# Ships already in the shop with a guessed price: key, name, group, country.
SHOP = [("wp_ptg_komar", "surface", "USSR"), ("plan_ss_romeo", "submarine", "China"), ("wp_msc_T43", "support", "USSR"),
        ("wp_bdk_alligator", "support", "USSR"), ("wp_bdk_ropucha", "support", "USSR"),
        ("wp_bdk_ivan_rogov", "support", "USSR"), ("plan_lst_yukan", "support", "China")]
EAST = {"USSR", "China", "East Germany", "Poland"}
NUCLEAR_WORDS = ("_ssn", "_ssbn", "_ssgn", "_cvn", "_cgn", "wp_cv_orel")


def group_of(kind):
    return "submarine" if kind == "submarine" else "support" if kind in ("sweeper", "landing", "supply") else "surface"


def targets():
    out = []
    items = {r["key"]: r for r in cat.read_rows("items.csv")}
    costs = {}
    for r in cat.read_rows("costs.csv"):
        costs.setdefault(r["key"], []).append([float(r["amount"]), r["currency"], int(r["year"]), r["confidence"], r["basis"]])
    for key, u in UNITS.items():
        if any(p[3] == "guess" for p in u["price"]):
            out.append((key, u["name"], group_of(u["kind"]), u["supplier"], int(u["kind"] == "carrier"), u["price"]))
    for key, group, country in SHOP:
        if any(p[3] == "guess" for p in costs[key]):
            out.append((key, items[key]["name"], group, country, 0, costs[key]))
    return out


def write_estimates(model, spread, rows):
    out = []
    for key, name, group, supplier, carrier, price in targets():
        guess = sum(cat.today(*p[:3]) for p in price)
        if key in NOT_NEW:
            out.append([key, name, f"{guess:.1f}", "", "", "", "yes", "second-hand or converted ship; the model prices new ships"])
            continue
        side, country = ("east", "China" if supplier == "China" else "USSR") if supplier in EAST else ("west", supplier)
        year = WARTIME.get(key, price[-1][2])
        nuclear = int(any(w in key for w in NUCLEAR_WORDS))
        s = ship(key, group, side, country, nuclear, carrier, year, game_facts(key))
        log = model.predict([s])[0]
        wide = spread * np.sqrt(1 + model.leverage([s])[0])
        # Extrapolating if fewer than four priced classes of the same kind, side and power are within three times its size.
        like = {r["class"] for r in rows if (r["group"], r["side"], r["nuclear"], r["carrier"]) == (group, side, nuclear, carrier)
                and 1 / 3 <= r["tonnes"] / s["tonnes"] <= 3}
        why = [f"only {len(like)} priced classes like it near its size"] if len(like) < 4 else []
        if country == "China":
            why.append("only 2 priced Chinese classes, both frigates or destroyers")
        if not min(r["year"] for r in rows) <= year <= max(r["year"] for r in rows):
            why.append("year outside the training years")
        out.append([key, name, f"{guess:.1f}"] + [f"{np.exp(v):.1f}" for v in (log, log - wide, log + wide)]
                   + ["yes" if why else "no", "; ".join(why)])
    with open(RESEARCH / "price-estimates.csv", "w", encoding="utf-8", newline="") as f:
        w = csv.writer(f)
        w.writerow(["key", "name", "guess_usd_m", "estimate_usd_m", "low_usd_m", "high_usd_m", "extrapolating", "note"])
        w.writerows(out)
    done = [(float(r[3]) / float(r[2]), r) for r in out if r[3]]
    moves = [abs(np.log(x)) for x, _ in done]
    print(f"\n{len(out)} targets, {len(done)} estimated, {sum(r[6] == 'yes' for _, r in done)} of those extrapolating. "
          f"Median move x{np.exp(np.median(moves)):.2f}; {np.mean(np.array(moves) > np.log(2)):.0%} move more than 2x; "
          f"{sum(x > 1 for x, _ in done)} up")
    for x, r in sorted(done, key=lambda t: -abs(np.log(t[0]))):
        print(f"   {r[0]:24s} {r[2]:>8s} -> {r[3]:>8s} ({r[4]} to {r[5]})  x{x:.2f} {r[6]} {r[7]}")


# Guesses to keep because the model has too little to go on. price-model.md gives the reasons.
KEEP_GUESS = {
    "Western boat under 200 t": ["usn_pb_pgm-39", "knm_ptg_hauk", "knm_ptg_snogg", "ir_pt_kaivan", "ir_ptg_kaivan", "ir_pt_parvin"],
    "Chinese boat, submarine or landing ship": ["plan_ap_qiongsha", "plan_msc_type_010", "plan_pt_shanghai2", "plan_pt_shanghai2b",
                                                "plan_ptg_type_024", "plan_ssg_wuhan"],
    "support ship, a kind the model overprices": ["usn_ae_kilauea", "ir_aor_delvar"],
    "nothing like it has a real price": ["wp_cv_orel", "wp_ssn_alfa"],
    "the model prices it out of line with a close relative": ["ins_ptg_aliya", "ins_ptg_hetz", "wp_ss_tango", "fr_ss_agosta", "pns_ss_hashmat"],
}
# Early Soviet nuclear submarines: halfway between the guess and the model, in logs.
# The Han's price is from a sale that fell through, and the November's has no year.
BLEND = {"wp_ssgn_echo2", "wp_ssn_victor1", "wp_ssgn_charlie1", "wp_ssn_november", "plan_ssn_han"}
MID_BUILD = {"rn_ssn_valiant": 1964, "rn_ssn_churchill": 1969, "rn_ssn_churchill_late": 1969, "rn_ssn_swiftsure": 1974}
# Weak prices that take the model's figure: the first two rest on figures now corrected, the last leaves out electronics.
REPLACE = {"usn_cg_belknap_72", "usn_cg_leahy_68", "usn_ddg_coontz_68", "wp_msc_kondor_II", "wp_msc_kondor_II_85", "wp_pkr_moskva",
           "ins_pt_saar", "ins_ptg_saar_2", "ins_ptg_saar_3"}   # the Sa'ars' price leaves out guns, radars and launchers
# Ships that take the price of a sister, or of the ship they copy.
SISTER = {"usn_ddg_adams_early_68": "usn_ddg_adams_early", "usn_ddg_adams_late_68": "usn_ddg_adams_late",
          "ran_ffg_adelaide_shorthull": "usn_ffg_oliver_hazard_perry", "ran_ss_oberon": "rn_ss_oberon", "rcn_ss_oberon": "rn_ss_oberon",
          "plan_msc_type_010": "wp_msc_T43"}


def write_pass(names, shrink, spread, rows):
    """Every ship not yet in the shop: its research price, the model's, and which to use."""
    shop, out = cat.read_costs()[0], []
    class_of = {r["key"]: r["class"] for r in rows if r["key"]}
    for key, u in UNITS.items():
        if key == "rocn_ss_hai_shih":       # its file copies another submarine's and has no size of its own
            facts = game_facts("usn_ss_balao_guppy_ii")
        else:
            facts = game_facts(key)
        # British nuclear submarines: their cost was spread over the building, so it is counted from the middle of it.
        price = [[p[0], p[1], MID_BUILD.get(key, p[2])] + p[3:] for p in u["price"]]
        source = sum(cat.today(*p[:3]) for p in price)
        trust = "guess" if any(p[3] == "guess" for p in price) else "low" if any(p[3] == "low" for p in price) else "real"
        east = u["supplier"] in EAST
        country = "China" if u["supplier"] == "China" else "USSR" if east else u["supplier"]
        s = ship(key, group_of(u["kind"]), "east" if east else "west", country, int(any(w in key for w in NUCLEAR_WORDS)),
                 int(u["kind"] == "carrier"), WARTIME.get(key, price[0][2]), facts)
        # A ship the model learned from is estimated without its own class, so the comparison is fair.
        used = [r for r in rows if r["class"] != class_of.get(key)]
        model = Model(names, shrink).fit(used)
        log = model.predict([s])[0]
        wide = spread * np.sqrt(1 + model.leverage([s])[0])
        estimate = float(np.exp(log))
        kept = next((why for why, keys in KEEP_GUESS.items() if key in keys), None)
        if key in SISTER:
            use, basis = shop[SISTER[key]], "sister ship's price"
        elif key in NOT_NEW:
            use, basis = source, "research guess: second-hand or converted"
        elif kept:
            use, basis = source, "research guess: " + kept
        elif key in BLEND:
            use, basis = (source * estimate) ** 0.5, "halfway between guess and model"
        elif key in REPLACE or trust == "guess":
            use, basis = estimate, "model"
        else:
            use, basis = source, "sourced price" if trust == "real" else "weak sourced price"
        out.append([key, u["name"], u["kind"], u["supplier"], f"{s['tonnes']:.0f}", price[0][2], trust, f"{source:.1f}", f"{estimate:.1f}",
                    f"{np.exp(log - wide):.1f}", f"{np.exp(log + wide):.1f}", f"{estimate / source:.2f}",
                    "yes" if key in class_of else "no", f"{use:.1f}", basis, " + ".join(p[4] for p in price)])
    with open(RESEARCH / "price-pass.csv", "w", encoding="utf-8", newline="") as f:
        w = csv.writer(f)
        w.writerow(["key", "name", "kind", "supplier", "tonnes", "price_year", "source_trust", "source_usd_m", "model_usd_m", "low_usd_m",
                    "high_usd_m", "model_over_source", "model_trained_on_it", "proposed_usd_m", "proposed_from", "source"])
        w.writerows(out)


# Prices in costs.csv that were left out of training: key, group, country, nuclear, carrier, year.
LEFT_OUT = [("usn_ddg_adams_early", "surface", "USA", 0, 0, 1960), ("usn_ff_garcia", "surface", "USA", 0, 0, 1963),
            ("usn_ffg_brooke", "surface", "USA", 0, 0, 1963), ("usn_cg_belknap", "surface", "USA", 0, 0, 1963),
            ("usn_cg_leahy", "surface", "USA", 0, 0, 1960), ("usn_ddg_coontz", "surface", "USA", 0, 0, 1959),
            ("usn_phm_pegasus", "surface", "USA", 0, 0, 1977), ("ara_fs_drummond", "surface", "France", 0, 0, 1978),
            ("wp_skr_petya2", "surface", "USSR", 0, 0, 1964), ("wp_ptg_osa2", "surface", "USSR", 0, 0, 1968),
            ("wp_ptg_tarantul", "surface", "USSR", 0, 0, 1985), ("wp_mrk_nanuchka", "surface", "USSR", 0, 0, 1975),
            ("wp_mpk_grisha3", "surface", "USSR", 0, 0, 1980), ("wp_rkr_kynda", "surface", "USSR", 0, 0, 1962),
            ("wp_bpk_kresta2", "surface", "USSR", 0, 0, 1970), ("wp_bpk_udaloy", "surface", "USSR", 0, 0, 1985),
            ("wp_rkr_kirov", "surface", "USSR", 1, 0, 1985), ("wp_takr_kiev", "surface", "USSR", 0, 1, 1975),
            ("plan_ff_chengdu", "surface", "China", 0, 0, 1956), ("plan_ffg_jiangdong", "surface", "China", 0, 0, 1975),
            ("plan_ptg_type_021", "surface", "China", 0, 0, 1980), ("plan_k_type_037", "surface", "China", 0, 0, 1980)]


def check_existing(model, names, shrink, rows):
    print("\nReal prices furthest from the model (each class left out in turn)")
    errors = cross_validate(lambda: Model(names, shrink), rows)
    for c, e in sorted(errors.items(), key=lambda t: -abs(t[1])):
        if abs(e) > np.log(1.9):
            print(f"   {c:26s} estimate / price = {np.exp(e):.2f}")
    print("\nPrices in costs.csv that rest on a guess or analogy, against the model")
    units = cat.read_costs()[0]
    for key, group, country, nuclear, carrier, year in LEFT_OUT:
        s = ship(key, group, "east" if country in EAST else "west", country, nuclear, carrier, year, game_facts(key))
        est = float(np.exp(model.predict([s])[0]))
        print(f"   {key:22s} costs.csv {units[key]:7.0f}  model {est:7.0f}  x{est / units[key]:.2f}")


if __name__ == "__main__":
    main()
