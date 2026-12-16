// Written by tools/fleets.py from tools/fleets.csv. Do not edit by hand.
namespace SacredDefence;

public static class FleetData
{
    public static readonly StartingFleet[] All =
    {
        new() { Doctrine = "Bastion defence", Bloc = "West", Value = 1500, Note = "F-14s and missile sites over the bastion, Oberons on the approaches, F-111s with Harpoon scouted by Nimrods, an inner screen",
            Units = new[]
            {
                ("iriaf_f-14a", 4), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 1), // E-2C Hawkeye
                ("usa_radar_tps-43", 1), // TPS-43 radar
                ("nato_sam_skyguard", 3), // Skyguard missile system
                ("rcn_ss_oberon", 3), // Ojibwa submarine
                ("raaf_f-111c", 3), // F-111C
                ("usn_eka-3b", 3), // EKA-3B Skywarrior
                ("rn_nimrod_mr2", 2), // Nimrod MR2
                ("usn_sh-3h", 6), // SH-3H Sea King
                ("fr_sa-321", 2), // Super Frelon
                ("usn_ff_knox_84", 1), // Knox frigate
                ("arg_itb_exocet", 4), // Exocet shore launcher
                ("usn_msc_adjutant", 2), // Adjutant minesweeper
                ("jmsdf_dd_takatsuki_84", 1), // Takatsuki 1984 destroyer
                ("ins_ptg_hetz", 1), // Hetz missile boat
                ("usn_ddg_coontz_68", 1), // Coontz 1968 destroyer
            } },
        new() { Doctrine = "Bastion defence", Bloc = "West", Value = 3000, Note = "A first nuclear hunter and a Nike Hercules site",
            Units = new[]
            {
                ("iriaf_f-14a", 6), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 1), // E-2C Hawkeye
                ("usa_radar_tps-43", 1), // TPS-43 radar
                ("nato_sam_skyguard", 5), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("rcn_ss_oberon", 3), // Ojibwa submarine
                ("usn_ssn_permit", 1), // Permit submarine
                ("raaf_f-111c", 3), // F-111C
                ("rn_nimrod_mr2", 2), // Nimrod MR2
                ("usn_sh-3h", 8), // SH-3H Sea King
                ("fr_sa-321", 2), // Super Frelon
                ("usn_ff_knox_84", 2), // Knox frigate
                ("arg_itb_exocet", 7), // Exocet shore launcher
                ("usn_msc_adjutant", 3), // Adjutant minesweeper
                ("jmsdf_dd_takatsuki_84", 1), // Takatsuki 1984 destroyer
                ("ins_ptg_hetz", 1), // Hetz missile boat
                ("usn_ddg_coontz_68", 1), // Coontz 1968 destroyer
                ("usn_ea-6b", 3), // EA-6B Prowler
            } },
        new() { Doctrine = "Bastion defence", Bloc = "West", Value = 4500, Note = "More hunters and strike aircraft; EA-6B jammers",
            Units = new[]
            {
                ("iriaf_f-14a", 8), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 2), // E-2C Hawkeye
                ("usa_radar_tps-43", 2), // TPS-43 radar
                ("nato_sam_skyguard", 5), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("rcn_ss_oberon", 5), // Ojibwa submarine
                ("usn_ssn_permit", 2), // Permit submarine
                ("raaf_f-111c", 11), // F-111C
                ("usn_ea-6b", 3), // EA-6B Prowler
                ("rn_nimrod_mr2", 7), // Nimrod MR2
                ("usn_sh-3h", 12), // SH-3H Sea King
                ("fr_sa-321", 4), // Super Frelon
                ("usn_ff_knox_84", 2), // Knox frigate
                ("arg_itb_exocet", 10), // Exocet shore launcher
                ("usn_msc_adjutant", 4), // Adjutant minesweeper
                ("jmsdf_dd_takatsuki_84", 2), // Takatsuki 1984 destroyer
                ("ins_ptg_hetz", 2), // Hetz missile boat
                ("usn_ddg_coontz_68", 1), // Coontz 1968 destroyer
            } },
        new() { Doctrine = "Bastion defence", Bloc = "West", Value = 6000, Note = "Sturgeons join; a stronger inner screen",
            Units = new[]
            {
                ("iriaf_f-14a", 12), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 2), // E-2C Hawkeye
                ("usa_radar_tps-43", 2), // TPS-43 radar
                ("nato_sam_skyguard", 6), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("rcn_ss_oberon", 6), // Ojibwa submarine
                ("usn_ssn_permit", 3), // Permit submarine
                ("usn_ssn_sturgeon", 1), // Sturgeon submarine
                ("raaf_f-111c", 15), // F-111C
                ("usn_ea-6b", 3), // EA-6B Prowler
                ("rn_nimrod_mr2", 8), // Nimrod MR2
                ("usn_sh-3h", 12), // SH-3H Sea King
                ("fr_sa-321", 4), // Super Frelon
                ("usn_ff_knox_84", 3), // Knox frigate
                ("arg_itb_exocet", 10), // Exocet shore launcher
                ("usn_msc_adjutant", 4), // Adjutant minesweeper
                ("jmsdf_dd_takatsuki_84", 2), // Takatsuki 1984 destroyer
                ("ins_ptg_hetz", 4), // Hetz missile boat
                ("usn_ddg_coontz_68", 1), // Coontz 1968 destroyer
            } },
        new() { Doctrine = "Bastion defence", Bloc = "West", Value = 9000, Note = "A surface strike group joins: cruiser, destroyers and their escorts",
            Units = new[]
            {
                ("iriaf_f-14a", 14), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 3), // E-2C Hawkeye
                ("usa_radar_tps-43", 3), // TPS-43 radar
                ("nato_sam_skyguard", 6), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 2), // Nike Hercules battery
                ("rcn_ss_oberon", 7), // Ojibwa submarine
                ("usn_ssn_permit", 4), // Permit submarine
                ("usn_ssn_sturgeon", 2), // Sturgeon submarine
                ("raaf_f-111c", 18), // F-111C
                ("usn_ea-6b", 4), // EA-6B Prowler
                ("rn_nimrod_mr2", 10), // Nimrod MR2
                ("usn_sh-3h", 14), // SH-3H Sea King
                ("fr_sa-321", 6), // Super Frelon
                ("usn_ff_knox_84", 4), // Knox frigate
                ("arg_itb_exocet", 10), // Exocet shore launcher
                ("usn_msc_adjutant", 6), // Adjutant minesweeper
                ("usn_cg_leahy", 1), // Leahy cruiser
                ("usn_dd_spruance", 1), // Spruance destroyer
                ("usn_ddg_adams_late", 1), // Adams late destroyer
                ("jmsdf_dd_takatsuki_84", 2), // Takatsuki 1984 destroyer
                ("ins_ptg_hetz", 4), // Hetz missile boat
                ("usn_ddg_coontz_68", 1), // Coontz 1968 destroyer
            } },
        new() { Doctrine = "Bastion defence", Bloc = "West", Value = 12000, Note = "The full bastion: two layers of submarines, a large strike force and a surface strike group",
            Units = new[]
            {
                ("iriaf_f-14a", 18), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 3), // E-2C Hawkeye
                ("usa_radar_tps-43", 3), // TPS-43 radar
                ("nato_sam_skyguard", 8), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 2), // Nike Hercules battery
                ("rcn_ss_oberon", 9), // Ojibwa submarine
                ("usn_ssn_permit", 4), // Permit submarine
                ("usn_ssn_sturgeon", 3), // Sturgeon submarine
                ("raaf_f-111c", 22), // F-111C
                ("usn_ea-6b", 6), // EA-6B Prowler
                ("rn_nimrod_mr2", 12), // Nimrod MR2
                ("usn_sh-3h", 16), // SH-3H Sea King
                ("fr_sa-321", 6), // Super Frelon
                ("usn_ff_knox_84", 5), // Knox frigate
                ("arg_itb_exocet", 12), // Exocet shore launcher
                ("usn_msc_adjutant", 6), // Adjutant minesweeper
                ("usn_cg_leahy", 2), // Leahy cruiser
                ("usn_dd_spruance", 2), // Spruance destroyer
                ("usn_ddg_adams_late", 1), // Adams late destroyer
                ("jmsdf_dd_takatsuki_84", 4), // Takatsuki 1984 destroyer
                ("ins_ptg_hetz", 6), // Hetz missile boat
                ("usn_ddg_coontz_68", 1), // Coontz 1968 destroyer
            } },
        new() { Doctrine = "Bastion defence", Bloc = "East", Value = 1500, Note = "MiG-23s and missile sites over the bastion, Tangos on the approaches, missile bombers with scouts and jammers, an inner screen",
            Units = new[]
            {
                ("wp_mig-23mld", 8), // MiG-23MLD
                ("wp_p-14_radar", 1), // P-14 radar
                ("wp_sam_site_sa-11_small", 2), // SA-11 battery
                ("wp_sam_site_sa-3", 1), // SA-3 site
                ("wp_ss_tango", 2), // Tango submarine
                ("wp_tu-16k", 4), // Tu-16K missile bomber
                ("wp_tu-22m2", 3), // Tu-22M2 missile bomber
                ("wp_tu-95rt", 2), // Tu-95RT scout
                ("wp_tu-16p", 3), // Tu-16P jammer
                ("wp_il-38", 5), // Il-38 patrol aircraft
                ("wp_mi-14", 6), // Mi-14 helicopter
                ("wp_mpk_grisha3", 3), // Grisha III corvette
                ("wp_asc_rubezh", 3), // Rubezh shore battery
                ("wp_msc_kondor", 2), // Kondor I minesweeper
                ("wp_mrk_nanuchka", 2), // Nanuchka missile corvette
                ("wp_p-18_radar", 2), // P-18 radar
                ("wp_mig-25pd", 4), // MiG-25PD
            } },
        new() { Doctrine = "Bastion defence", Bloc = "East", Value = 3000, Note = "A first Victor III, more bombers and a first cruise-missile submarine",
            Units = new[]
            {
                ("wp_mig-23mld", 11), // MiG-23MLD
                ("wp_p-14_radar", 1), // P-14 radar
                ("wp_sam_site_sa-11_small", 2), // SA-11 battery
                ("wp_sam_site_sa-3", 1), // SA-3 site
                ("wp_ssn_victor3", 1), // Victor III submarine
                ("wp_ss_tango", 2), // Tango submarine
                ("wp_ss_kilo", 2), // Kilo submarine
                ("wp_ssgn_charlie1", 1), // Charlie I missile submarine
                ("wp_tu-16k", 4), // Tu-16K missile bomber
                ("wp_tu-22m2", 7), // Tu-22M2 missile bomber
                ("wp_tu-95rt", 3), // Tu-95RT scout
                ("wp_tu-16p", 4), // Tu-16P jammer
                ("wp_il-38", 6), // Il-38 patrol aircraft
                ("wp_mi-14", 8), // Mi-14 helicopter
                ("wp_mpk_grisha3", 4), // Grisha III corvette
                ("wp_asc_rubezh", 4), // Rubezh shore battery
                ("wp_asc_redut", 1), // Redut shore launcher
                ("wp_msc_kondor", 3), // Kondor I minesweeper
                ("wp_mrk_nanuchka", 2), // Nanuchka missile corvette
                ("wp_p-18_radar", 2), // P-18 radar
                ("wp_mig-25pd", 5), // MiG-25PD
            } },
        new() { Doctrine = "Bastion defence", Bloc = "East", Value = 4500, Note = "A larger Backfire force and an SA-10 site",
            Units = new[]
            {
                ("wp_mig-23mld", 14), // MiG-23MLD
                ("wp_p-14_radar", 2), // P-14 radar
                ("wp_sam_site_sa-11_small", 3), // SA-11 battery
                ("wp_sam_site_sa-3", 2), // SA-3 site
                ("wp_ssn_victor3", 2), // Victor III submarine
                ("wp_ss_tango", 2), // Tango submarine
                ("wp_ss_kilo", 2), // Kilo submarine
                ("wp_ssgn_charlie1", 2), // Charlie I missile submarine
                ("wp_tu-16k", 4), // Tu-16K missile bomber
                ("wp_tu-22m2", 10), // Tu-22M2 missile bomber
                ("wp_tu-95rt", 4), // Tu-95RT scout
                ("wp_tu-16p", 6), // Tu-16P jammer
                ("wp_il-38", 8), // Il-38 patrol aircraft
                ("wp_mi-14", 10), // Mi-14 helicopter
                ("wp_mpk_grisha3", 5), // Grisha III corvette
                ("wp_asc_rubezh", 5), // Rubezh shore battery
                ("wp_asc_redut", 2), // Redut shore launcher
                ("wp_msc_kondor", 4), // Kondor I minesweeper
                ("wp_mrk_nanuchka", 3), // Nanuchka missile corvette
                ("wp_p-18_radar", 3), // P-18 radar
                ("wp_sam_site_sa-10", 1), // SA-10 site
                ("wp_mig-25pd", 6), // MiG-25PD
            } },
        new() { Doctrine = "Bastion defence", Bloc = "East", Value = 6000, Note = "Two layers of submarines and a stronger inner screen",
            Units = new[]
            {
                ("wp_mig-23mld", 16), // MiG-23MLD
                ("wp_p-14_radar", 2), // P-14 radar
                ("wp_sam_site_sa-11_small", 4), // SA-11 battery
                ("wp_sam_site_sa-3", 2), // SA-3 site
                ("wp_sam_site_sa-10", 1), // SA-10 site
                ("wp_ssn_victor3", 3), // Victor III submarine
                ("wp_ss_tango", 2), // Tango submarine
                ("wp_ss_kilo", 2), // Kilo submarine
                ("wp_ssgn_charlie1", 2), // Charlie I missile submarine
                ("wp_ssgn_charlie2", 1), // Charlie II missile submarine
                ("wp_tu-16k", 4), // Tu-16K missile bomber
                ("wp_tu-22m2", 14), // Tu-22M2 missile bomber
                ("wp_tu-95rt", 6), // Tu-95RT scout
                ("wp_tu-16p", 6), // Tu-16P jammer
                ("wp_il-38", 10), // Il-38 patrol aircraft
                ("wp_mi-14", 12), // Mi-14 helicopter
                ("wp_mpk_grisha3", 6), // Grisha III corvette
                ("wp_asc_rubezh", 6), // Rubezh shore battery
                ("wp_asc_redut", 2), // Redut shore launcher
                ("wp_msc_kondor", 4), // Kondor I minesweeper
                ("wp_mrk_nanuchka", 4), // Nanuchka missile corvette
                ("wp_p-18_radar", 3), // P-18 radar
                ("wp_mig-25pd", 8), // MiG-25PD
            } },
        new() { Doctrine = "Bastion defence", Bloc = "East", Value = 9000, Note = "A surface strike group joins: a Slava and a Modified Kashin",
            Units = new[]
            {
                ("wp_mig-23mld", 20), // MiG-23MLD
                ("wp_p-14_radar", 3), // P-14 radar
                ("wp_sam_site_sa-11_small", 4), // SA-11 battery
                ("wp_sam_site_sa-3", 3), // SA-3 site
                ("wp_sam_site_sa-10", 1), // SA-10 site
                ("wp_ssn_victor3", 5), // Victor III submarine
                ("wp_ss_tango", 2), // Tango submarine
                ("wp_ss_kilo", 2), // Kilo submarine
                ("wp_ssgn_charlie1", 2), // Charlie I missile submarine
                ("wp_ssgn_charlie2", 2), // Charlie II missile submarine
                ("wp_tu-16k", 4), // Tu-16K missile bomber
                ("wp_tu-22m2", 16), // Tu-22M2 missile bomber
                ("wp_tu-95rt", 8), // Tu-95RT scout
                ("wp_tu-16p", 8), // Tu-16P jammer
                ("wp_il-38", 12), // Il-38 patrol aircraft
                ("wp_mi-14", 14), // Mi-14 helicopter
                ("wp_mpk_grisha3", 8), // Grisha III corvette
                ("wp_asc_rubezh", 8), // Rubezh shore battery
                ("wp_asc_redut", 3), // Redut shore launcher
                ("wp_msc_kondor", 6), // Kondor I minesweeper
                ("wp_rkr_slava", 1), // Slava cruiser
                ("wp_mrk_nanuchka", 4), // Nanuchka missile corvette
                ("wp_p-18_radar", 4), // P-18 radar
                ("wp_mig-25pd", 10), // MiG-25PD
                ("wp_bpk_kashin_mod", 1), // Modified Kashin destroyer
            } },
        new() { Doctrine = "Bastion defence", Bloc = "East", Value = 12000, Note = "The full bastion: two layers of submarines, a large bomber force and a surface strike group",
            Units = new[]
            {
                ("wp_mig-23mld", 24), // MiG-23MLD
                ("wp_p-14_radar", 3), // P-14 radar
                ("wp_sam_site_sa-11_small", 6), // SA-11 battery
                ("wp_sam_site_sa-3", 3), // SA-3 site
                ("wp_sam_site_sa-10", 2), // SA-10 site
                ("wp_ssn_victor3", 7), // Victor III submarine
                ("wp_ss_tango", 2), // Tango submarine
                ("wp_ss_kilo", 2), // Kilo submarine
                ("wp_ssgn_charlie1", 2), // Charlie I missile submarine
                ("wp_ssgn_charlie2", 3), // Charlie II missile submarine
                ("wp_tu-16k", 4), // Tu-16K missile bomber
                ("wp_tu-22m2", 16), // Tu-22M2 missile bomber
                ("wp_tu-95rt", 8), // Tu-95RT scout
                ("wp_tu-16p", 8), // Tu-16P jammer
                ("wp_il-38", 14), // Il-38 patrol aircraft
                ("wp_mi-14", 16), // Mi-14 helicopter
                ("wp_mpk_grisha3", 9), // Grisha III corvette
                ("wp_asc_rubezh", 10), // Rubezh shore battery
                ("wp_asc_redut", 4), // Redut shore launcher
                ("wp_msc_kondor", 6), // Kondor I minesweeper
                ("wp_rkr_slava", 1), // Slava cruiser
                ("wp_bpk_udaloy", 2), // Udaloy destroyer
                ("wp_em_sovremenny", 1), // Sovremenny destroyer
                ("wp_mrk_nanuchka", 4), // Nanuchka missile corvette
                ("wp_p-18_radar", 4), // P-18 radar
                ("wp_mig-25pd", 12), // MiG-25PD
            } },
        new() { Doctrine = "Forward Maritime Strategy", Bloc = "West", Value = 1500, Note = "No big-deck carrier yet: F-111s with F-14 escort and jammers, a submarine and patrol aircraft forward, an escort pair",
            Units = new[]
            {
                ("iriaf_f-14a", 4), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 1), // E-2C Hawkeye
                ("usa_radar_tps-43", 1), // TPS-43 radar
                ("nato_sam_skyguard", 2), // Skyguard missile system
                ("usn_p-3c", 2), // P-3C Orion
                ("usn_sh-3h", 4), // SH-3H Sea King
                ("raaf_f-111c", 3), // F-111C
                ("usn_eka-3b", 3), // EKA-3B Skywarrior
                ("usn_ddg_adams_late", 1), // Adams late destroyer
                ("usn_ff_knox_84", 1), // Knox frigate
                ("rn_ao_leaf", 1), // Leaf support tanker
                ("usn_msc_adjutant", 4), // Adjutant minesweeper
                ("jmsdf_dd_takatsuki_84", 1), // Takatsuki 1984 destroyer
            } },
        new() { Doctrine = "Forward Maritime Strategy", Bloc = "West", Value = 3000, Note = "More strike aircraft, submarines and escorts",
            Units = new[]
            {
                ("iriaf_f-14a", 6), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 2), // E-2C Hawkeye
                ("usa_radar_tps-43", 1), // TPS-43 radar
                ("nato_sam_skyguard", 3), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("usn_ssn_permit", 1), // Permit submarine
                ("usn_p-3c", 2), // P-3C Orion
                ("usn_sh-3h", 4), // SH-3H Sea King
                ("raaf_f-111c", 10), // F-111C
                ("usn_ddg_adams_late", 1), // Adams late destroyer
                ("usn_ff_knox_84", 2), // Knox frigate
                ("rn_ao_leaf", 1), // Leaf support tanker
                ("usn_msc_adjutant", 4), // Adjutant minesweeper
                ("jmsdf_dd_takatsuki_84", 1), // Takatsuki 1984 destroyer
                ("usn_ea-6b", 3), // EA-6B Prowler
            } },
        new() { Doctrine = "Forward Maritime Strategy", Bloc = "West", Value = 4500, Note = "Sturgeons with anti-ship Tomahawk forward",
            Units = new[]
            {
                ("iriaf_f-14a", 7), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 2), // E-2C Hawkeye
                ("usa_radar_tps-43", 2), // TPS-43 radar
                ("nato_sam_skyguard", 3), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("usn_ssn_sturgeon", 3), // Sturgeon submarine
                ("usn_p-3c", 2), // P-3C Orion
                ("usn_sh-3h", 6), // SH-3H Sea King
                ("raaf_f-111c", 14), // F-111C
                ("usn_ea-6b", 3), // EA-6B Prowler
                ("usn_ddg_adams_late", 1), // Adams late destroyer
                ("usn_ff_knox_84", 3), // Knox frigate
                ("rn_ao_leaf", 1), // Leaf support tanker
                ("usn_msc_adjutant", 4), // Adjutant minesweeper
                ("jmsdf_dd_takatsuki_84", 1), // Takatsuki 1984 destroyer
            } },
        new() { Doctrine = "Forward Maritime Strategy", Bloc = "West", Value = 6000, Note = "The last step before a big-deck carrier: a cruiser joins",
            Units = new[]
            {
                ("iriaf_f-14a", 10), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 2), // E-2C Hawkeye
                ("usa_radar_tps-43", 2), // TPS-43 radar
                ("nato_sam_skyguard", 4), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("usn_ssn_sturgeon", 4), // Sturgeon submarine
                ("usn_p-3c", 4), // P-3C Orion
                ("usn_sh-3h", 6), // SH-3H Sea King
                ("raaf_f-111c", 19), // F-111C
                ("usn_ea-6b", 4), // EA-6B Prowler
                ("usn_ff_knox_84", 3), // Knox frigate
                ("usn_cg_leahy", 1), // Leahy cruiser
                ("rn_ao_leaf", 1), // Leaf support tanker
                ("usn_msc_adjutant", 4), // Adjutant minesweeper
                ("jmsdf_dd_takatsuki_84", 2), // Takatsuki 1984 destroyer
            } },
        new() { Doctrine = "Forward Maritime Strategy", Bloc = "West", Value = 9000, Note = "A full carrier battle group guarded by two Leahys; Skyguard sites guard home",
            Units = new[]
            {
                ("usa_radar_tps-43", 2), // TPS-43 radar
                ("nato_sam_skyguard", 5), // Skyguard missile system
                ("usn_ssn_sturgeon", 4), // Sturgeon submarine
                ("usn_p-3c", 4), // P-3C Orion
                ("usn_ea-6b", 4), // EA-6B Prowler
                ("usn_ff_knox_84", 3), // Knox frigate
                ("usn_cg_leahy", 2), // Leahy cruiser
                ("rn_ao_leaf", 1), // Leaf support tanker
                ("usn_msc_adjutant", 4), // Adjutant minesweeper
                ("usn_cv_kitty_hawk", 1), // Kitty Hawk carrier
                ("usn_f-14a", 24), // F-14A Tomcat
                ("usn_a-7e", 12), // A-7E Corsair II
                ("usn_a-6e", 10), // A-6E Intruder
                ("usn_e-2c", 3), // E-2C Hawkeye
                ("usn_s-3a", 6), // S-3A Viking
                ("usn_sh-3h", 6), // SH-3H Sea King
                ("jmsdf_dd_takatsuki_84", 2), // Takatsuki 1984 destroyer
            } },
        new() { Doctrine = "Forward Maritime Strategy", Bloc = "West", Value = 12000, Note = "A carrier battle group and a surface action group with land-attack Tomahawks",
            Units = new[]
            {
                ("iriaf_f-14a", 8), // F-14A Tomcat (Iranian)
                ("usa_radar_tps-43", 2), // TPS-43 radar
                ("nato_sam_skyguard", 5), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("usn_ssn_sturgeon", 5), // Sturgeon submarine
                ("usn_p-3c", 4), // P-3C Orion
                ("usn_ea-6b", 4), // EA-6B Prowler
                ("usn_ff_knox_84", 3), // Knox frigate
                ("usn_cg_leahy", 3), // Leahy cruiser
                ("usn_dd_spruance_vls", 2), // Spruance VLS destroyer
                ("rn_ao_leaf", 1), // Leaf support tanker
                ("usn_aoe_sacramento", 1), // Sacramento fast combat support ship
                ("usn_msc_adjutant", 5), // Adjutant minesweeper
                ("usn_cv_kitty_hawk", 1), // Kitty Hawk carrier
                ("usn_f-14a", 24), // F-14A Tomcat
                ("usn_a-7e", 18), // A-7E Corsair II
                ("usn_a-6e", 10), // A-6E Intruder
                ("usn_e-2c", 4), // E-2C Hawkeye
                ("usn_s-3a", 8), // S-3A Viking
                ("usn_sh-3h", 11), // SH-3H Sea King
                ("jmsdf_dd_takatsuki_84", 2), // Takatsuki 1984 destroyer
            } },
        new() { Doctrine = "Forward Maritime Strategy", Bloc = "East", Value = 1500, Note = "The East sells no big-deck carrier, so the navy fights forward from land: Backfires with fighter escort and jammers, Tangos and a Kashin",
            Units = new[]
            {
                ("wp_mig-23mld", 8), // MiG-23MLD
                ("wp_p-14_radar", 1), // P-14 radar
                ("wp_sam_site_sa-11_small", 2), // SA-11 battery
                ("wp_sam_site_sa-3", 1), // SA-3 site
                ("wp_ss_tango", 2), // Tango submarine
                ("wp_tu-142m", 2), // Tu-142M patrol aircraft
                ("wp_il-38", 2), // Il-38 patrol aircraft
                ("wp_mi-14", 4), // Mi-14 helicopter
                ("wp_tu-22m2", 3), // Tu-22M2 missile bomber
                ("wp_su-24m", 4), // Su-24M
                ("wp_tu-16p", 3), // Tu-16P jammer
                ("wp_bpk_kashin_mod", 1), // Modified Kashin destroyer
                ("wp_vt_boris_chilikin", 1), // Boris Chilikin oiler
                ("wp_msc_kondor", 2), // Kondor I minesweeper
                ("wp_mig-25bm", 4), // MiG-25BM
                ("wp_p-18_radar", 2), // P-18 radar
                ("wp_mig-25pd", 4), // MiG-25PD
            } },
        new() { Doctrine = "Forward Maritime Strategy", Bloc = "East", Value = 3000, Note = "The East sells no big-deck carrier: more bombers, a Victor III and destroyers",
            Units = new[]
            {
                ("wp_mig-23mld", 11), // MiG-23MLD
                ("wp_p-14_radar", 1), // P-14 radar
                ("wp_sam_site_sa-11_small", 2), // SA-11 battery
                ("wp_sam_site_sa-3", 1), // SA-3 site
                ("wp_ssn_victor3", 1), // Victor III submarine
                ("wp_ss_tango", 2), // Tango submarine
                ("wp_tu-142m", 3), // Tu-142M patrol aircraft
                ("wp_il-38", 2), // Il-38 patrol aircraft
                ("wp_mi-14", 4), // Mi-14 helicopter
                ("wp_tu-22m2", 8), // Tu-22M2 missile bomber
                ("wp_su-24m", 6), // Su-24M
                ("wp_tu-16p", 4), // Tu-16P jammer
                ("wp_bpk_kashin_mod", 1), // Modified Kashin destroyer
                ("wp_bpk_udaloy", 1), // Udaloy destroyer
                ("wp_vt_boris_chilikin", 1), // Boris Chilikin oiler
                ("wp_msc_kondor", 2), // Kondor I minesweeper
                ("wp_mig-25bm", 4), // MiG-25BM
                ("wp_p-18_radar", 2), // P-18 radar
                ("wp_mig-25pd", 5), // MiG-25PD
            } },
        new() { Doctrine = "Forward Maritime Strategy", Bloc = "East", Value = 4500, Note = "The East sells no big-deck carrier: a larger bomber force, and a landing ship",
            Units = new[]
            {
                ("wp_mig-23mld", 15), // MiG-23MLD
                ("wp_p-14_radar", 2), // P-14 radar
                ("wp_sam_site_sa-11_small", 3), // SA-11 battery
                ("wp_sam_site_sa-3", 1), // SA-3 site
                ("wp_ssn_victor3", 2), // Victor III submarine
                ("wp_ss_tango", 2), // Tango submarine
                ("wp_tu-142m", 4), // Tu-142M patrol aircraft
                ("wp_il-38", 3), // Il-38 patrol aircraft
                ("wp_mi-14", 6), // Mi-14 helicopter
                ("wp_tu-22m2", 10), // Tu-22M2 missile bomber
                ("wp_su-24m", 6), // Su-24M
                ("wp_tu-16p", 4), // Tu-16P jammer
                ("wp_bpk_kashin_mod", 1), // Modified Kashin destroyer
                ("wp_em_sovremenny", 1), // Sovremenny destroyer
                ("wp_bpk_udaloy", 1), // Udaloy destroyer
                ("wp_vt_boris_chilikin", 1), // Boris Chilikin oiler
                ("wp_msc_kondor", 3), // Kondor I minesweeper
                ("wp_bdk_ropucha", 1), // Ropucha landing ship
                ("wp_mig-25bm", 6), // MiG-25BM
                ("wp_p-18_radar", 3), // P-18 radar
                ("wp_mig-25pd", 8), // MiG-25PD
            } },
        new() { Doctrine = "Forward Maritime Strategy", Bloc = "East", Value = 6000, Note = "The East sells no big-deck carrier: a surface group of four destroyers, and landing ships",
            Units = new[]
            {
                ("wp_mig-23mld", 17), // MiG-23MLD
                ("wp_p-14_radar", 2), // P-14 radar
                ("wp_sam_site_sa-11_small", 4), // SA-11 battery
                ("wp_sam_site_sa-3", 2), // SA-3 site
                ("wp_sam_site_sa-10", 1), // SA-10 site
                ("wp_ssn_victor3", 3), // Victor III submarine
                ("wp_ss_tango", 2), // Tango submarine
                ("wp_tu-142m", 4), // Tu-142M patrol aircraft
                ("wp_il-38", 4), // Il-38 patrol aircraft
                ("wp_mi-14", 6), // Mi-14 helicopter
                ("wp_tu-22m2", 11), // Tu-22M2 missile bomber
                ("wp_su-24m", 6), // Su-24M
                ("wp_tu-16p", 6), // Tu-16P jammer
                ("wp_bpk_kashin_mod", 1), // Modified Kashin destroyer
                ("wp_em_sovremenny", 1), // Sovremenny destroyer
                ("wp_bpk_udaloy", 2), // Udaloy destroyer
                ("wp_vt_boris_chilikin", 1), // Boris Chilikin oiler
                ("wp_msc_kondor", 3), // Kondor I minesweeper
                ("wp_bdk_ropucha", 2), // Ropucha landing ship
                ("wp_mig-25bm", 6), // MiG-25BM
                ("wp_p-18_radar", 3), // P-18 radar
                ("wp_mig-25pd", 10), // MiG-25PD
            } },
        new() { Doctrine = "Forward Maritime Strategy", Bloc = "East", Value = 9000, Note = "The East sells no big-deck carrier: a surface action group led by a Kara, and an amphibious group",
            Units = new[]
            {
                ("wp_mig-23mld", 21), // MiG-23MLD
                ("wp_p-14_radar", 3), // P-14 radar
                ("wp_sam_site_sa-11_small", 4), // SA-11 battery
                ("wp_sam_site_sa-3", 2), // SA-3 site
                ("wp_sam_site_sa-10", 1), // SA-10 site
                ("wp_ssn_victor3", 4), // Victor III submarine
                ("wp_ss_tango", 2), // Tango submarine
                ("wp_tu-142m", 6), // Tu-142M patrol aircraft
                ("wp_il-38", 4), // Il-38 patrol aircraft
                ("wp_mi-14", 8), // Mi-14 helicopter
                ("wp_tu-22m2", 16), // Tu-22M2 missile bomber
                ("wp_su-24m", 9), // Su-24M
                ("wp_tu-16p", 8), // Tu-16P jammer
                ("wp_em_sovremenny", 3), // Sovremenny destroyer
                ("wp_bpk_udaloy", 2), // Udaloy destroyer
                ("wp_bpk_kara", 1), // Kara cruiser
                ("wp_vt_boris_chilikin", 2), // Boris Chilikin oiler
                ("wp_msc_kondor", 4), // Kondor I minesweeper
                ("wp_bdk_ropucha", 3), // Ropucha landing ship
                ("wp_bdk_ivan_rogov", 1), // Ivan Rogov dock landing ship
                ("wp_mig-25bm", 8), // MiG-25BM
                ("wp_p-18_radar", 4), // P-18 radar
                ("wp_mig-25pd", 12), // MiG-25PD
            } },
        new() { Doctrine = "Forward Maritime Strategy", Bloc = "East", Value = 12000, Note = "The East sells no big-deck carrier: a larger surface group with two Karas, and a larger bomber force",
            Units = new[]
            {
                ("wp_mig-23mld", 28), // MiG-23MLD
                ("wp_p-14_radar", 3), // P-14 radar
                ("wp_sam_site_sa-11_small", 6), // SA-11 battery
                ("wp_sam_site_sa-3", 3), // SA-3 site
                ("wp_sam_site_sa-10", 2), // SA-10 site
                ("wp_ssn_victor3", 6), // Victor III submarine
                ("wp_ss_tango", 2), // Tango submarine
                ("wp_tu-142m", 8), // Tu-142M patrol aircraft
                ("wp_il-38", 6), // Il-38 patrol aircraft
                ("wp_mi-14", 8), // Mi-14 helicopter
                ("wp_tu-22m2", 20), // Tu-22M2 missile bomber
                ("wp_su-24m", 9), // Su-24M
                ("wp_tu-16p", 10), // Tu-16P jammer
                ("wp_em_sovremenny", 3), // Sovremenny destroyer
                ("wp_bpk_udaloy", 3), // Udaloy destroyer
                ("wp_bpk_kara", 2), // Kara cruiser
                ("wp_vt_boris_chilikin", 3), // Boris Chilikin oiler
                ("wp_msc_kondor", 4), // Kondor I minesweeper
                ("wp_bdk_ropucha", 4), // Ropucha landing ship
                ("wp_bdk_ivan_rogov", 1), // Ivan Rogov dock landing ship
                ("wp_mig-25bm", 8), // MiG-25BM
                ("wp_p-18_radar", 4), // P-18 radar
                ("wp_mig-25pd", 16), // MiG-25PD
            } },
        new() { Doctrine = "Eastern Atlantic anti-submarine", Bloc = "West", Value = 1500, Note = "Oberons and Nimrods form a barrier; Knox escorts with the convoys; F-14s and an E-2C over the bases",
            Units = new[]
            {
                ("iriaf_f-14a", 5), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 1), // E-2C Hawkeye
                ("usa_radar_tps-43", 1), // TPS-43 radar
                ("nato_sam_skyguard", 2), // Skyguard missile system
                ("rcn_ss_oberon", 4), // Ojibwa submarine
                ("rn_nimrod_mr2", 7), // Nimrod MR2
                ("usn_ff_knox_84", 1), // Knox frigate
                ("usn_sh-3h", 6), // SH-3H Sea King
                ("fr_sa-321", 2), // Super Frelon
                ("arg_itb_exocet", 4), // Exocet shore launcher
                ("usn_msc_adjutant", 2), // Adjutant minesweeper
                ("rn_ao_leaf", 1), // Leaf support tanker
                ("usn_eka-3b", 3), // EKA-3B Skywarrior
                ("rn_lynx_has2", 2), // Lynx
                ("usn_ffg_brooke", 1), // Brooke frigate
            } },
        new() { Doctrine = "Eastern Atlantic anti-submarine", Bloc = "West", Value = 3000, Note = "A deeper barrier, more escorts and a Nike Hercules site",
            Units = new[]
            {
                ("iriaf_f-14a", 5), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 2), // E-2C Hawkeye
                ("usa_radar_tps-43", 1), // TPS-43 radar
                ("nato_sam_skyguard", 3), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("rcn_ss_oberon", 4), // Ojibwa submarine
                ("rn_nimrod_mr2", 8), // Nimrod MR2
                ("usn_ff_knox_84", 2), // Knox frigate
                ("usn_sh-3h", 8), // SH-3H Sea King
                ("fr_sa-321", 2), // Super Frelon
                ("arg_itb_exocet", 4), // Exocet shore launcher
                ("usn_msc_adjutant", 3), // Adjutant minesweeper
                ("rn_ao_leaf", 1), // Leaf support tanker
                ("usn_eka-3b", 3), // EKA-3B Skywarrior
                ("jmsdf_dd_takatsuki_84", 1), // Takatsuki 1984 destroyer
                ("rn_lynx_has2", 2), // Lynx
                ("usn_ffg_brooke", 1), // Brooke frigate
            } },
        new() { Doctrine = "Eastern Atlantic anti-submarine", Bloc = "West", Value = 4500, Note = "A dense barrier and escort groups for two convoys; no carrier yet",
            Units = new[]
            {
                ("iriaf_f-14a", 7), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 2), // E-2C Hawkeye
                ("usa_radar_tps-43", 2), // TPS-43 radar
                ("nato_sam_skyguard", 3), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("rcn_ss_oberon", 6), // Ojibwa submarine
                ("usn_ssn_permit", 4), // Permit submarine
                ("rn_nimrod_mr2", 13), // Nimrod MR2
                ("usn_ff_knox_84", 2), // Knox frigate
                ("usn_sh-3h", 11), // SH-3H Sea King
                ("fr_sa-321", 4), // Super Frelon
                ("arg_itb_exocet", 6), // Exocet shore launcher
                ("usn_msc_adjutant", 4), // Adjutant minesweeper
                ("rn_ao_leaf", 1), // Leaf support tanker
                ("usn_eka-3b", 3), // EKA-3B Skywarrior
                ("jmsdf_dd_takatsuki_84", 1), // Takatsuki 1984 destroyer
                ("rn_lynx_has2", 3), // Lynx
                ("usn_ffg_brooke", 2), // Brooke frigate
            } },
        new() { Doctrine = "Eastern Atlantic anti-submarine", Bloc = "West", Value = 6000, Note = "An anti-submarine carrier joins, guarded by a Takatsuki",
            Units = new[]
            {
                ("iriaf_f-14a", 7), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 2), // E-2C Hawkeye
                ("usa_radar_tps-43", 2), // TPS-43 radar
                ("nato_sam_skyguard", 4), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("rcn_ss_oberon", 6), // Ojibwa submarine
                ("usn_ssn_permit", 5), // Permit submarine
                ("rn_nimrod_mr2", 13), // Nimrod MR2
                ("usn_ff_knox_84", 2), // Knox frigate
                ("usn_sh-3h", 14), // SH-3H Sea King
                ("fr_sa-321", 4), // Super Frelon
                ("arg_itb_exocet", 6), // Exocet shore launcher
                ("usn_msc_adjutant", 4), // Adjutant minesweeper
                ("rn_ao_leaf", 2), // Leaf support tanker
                ("usn_eka-3b", 3), // EKA-3B Skywarrior
                ("rn_cvs_invincible", 1), // Invincible carrier
                ("rn_frs1", 5), // Sea Harrier FRS1
                ("jmsdf_dd_takatsuki_84", 1), // Takatsuki 1984 destroyer
                ("rn_lynx_has2", 4), // Lynx
                ("usn_ffg_brooke", 2), // Brooke frigate
            } },
        new() { Doctrine = "Eastern Atlantic anti-submarine", Bloc = "West", Value = 9000, Note = "Two anti-submarine carrier groups, guarded by two Takatsukis and two Sheffields",
            Units = new[]
            {
                ("iriaf_f-14a", 9), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 2), // E-2C Hawkeye
                ("usa_radar_tps-43", 2), // TPS-43 radar
                ("nato_sam_skyguard", 4), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("rcn_ss_oberon", 6), // Ojibwa submarine
                ("usn_ssn_permit", 6), // Permit submarine
                ("rn_nimrod_mr2", 14), // Nimrod MR2
                ("usn_ff_knox_84", 3), // Knox frigate
                ("usn_sh-3h", 22), // SH-3H Sea King
                ("fr_sa-321", 4), // Super Frelon
                ("arg_itb_exocet", 8), // Exocet shore launcher
                ("usn_msc_adjutant", 5), // Adjutant minesweeper
                ("rn_ao_leaf", 2), // Leaf support tanker
                ("usn_eka-3b", 3), // EKA-3B Skywarrior
                ("rn_cvs_invincible", 2), // Invincible carrier
                ("rn_frs1", 10), // Sea Harrier FRS1
                ("rn_ddg_sheffield", 2), // Sheffield destroyer
                ("jmsdf_dd_takatsuki_84", 2), // Takatsuki 1984 destroyer
                ("rn_lynx_has2", 4), // Lynx
                ("usn_ffg_brooke", 2), // Brooke frigate
            } },
        new() { Doctrine = "Eastern Atlantic anti-submarine", Bloc = "West", Value = 12000, Note = "Two carrier groups with cruiser guards, a dense barrier and many escorts",
            Units = new[]
            {
                ("iriaf_f-14a", 11), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 2), // E-2C Hawkeye
                ("usa_radar_tps-43", 3), // TPS-43 radar
                ("nato_sam_skyguard", 4), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("rcn_ss_oberon", 6), // Ojibwa submarine
                ("usn_ssn_permit", 10), // Permit submarine
                ("rn_nimrod_mr2", 18), // Nimrod MR2
                ("usn_ff_knox_84", 4), // Knox frigate
                ("usn_sh-3h", 29), // SH-3H Sea King
                ("fr_sa-321", 4), // Super Frelon
                ("arg_itb_exocet", 8), // Exocet shore launcher
                ("usn_msc_adjutant", 6), // Adjutant minesweeper
                ("rn_ao_leaf", 3), // Leaf support tanker
                ("usn_eka-3b", 3), // EKA-3B Skywarrior
                ("rn_cvs_invincible", 2), // Invincible carrier
                ("rn_frs1", 10), // Sea Harrier FRS1
                ("rn_ddg_sheffield", 4), // Sheffield destroyer
                ("usn_cg_leahy", 2), // Leahy cruiser
                ("jmsdf_dd_takatsuki_84", 2), // Takatsuki 1984 destroyer
                ("rn_lynx_has2", 4), // Lynx
                ("usn_ffg_brooke", 2), // Brooke frigate
                ("usn_p-3c", 1), // P-3C Orion
            } },
        new() { Doctrine = "Eastern Atlantic anti-submarine", Bloc = "East", Value = 1500, Note = "Tangos and Il-38s form a barrier; Krivak escorts with the convoys; Tu-16 missile bombers against surface ships",
            Units = new[]
            {
                ("wp_mig-23mld", 8), // MiG-23MLD
                ("wp_p-14_radar", 1), // P-14 radar
                ("wp_sam_site_sa-11_small", 2), // SA-11 battery
                ("wp_sam_site_sa-3", 1), // SA-3 site
                ("wp_ss_tango", 2), // Tango submarine
                ("wp_il-38", 6), // Il-38 patrol aircraft
                ("wp_tu-142m", 3), // Tu-142M patrol aircraft
                ("wp_mi-14", 6), // Mi-14 helicopter
                ("wp_asc_rubezh", 2), // Rubezh shore battery
                ("wp_msc_kondor", 2), // Kondor I minesweeper
                ("wp_vt_boris_chilikin", 1), // Boris Chilikin oiler
                ("wp_tu-16k", 6), // Tu-16K missile bomber
                ("wp_tu-16p", 3), // Tu-16P jammer
                ("wp_skr_krivak1", 1), // Krivak I frigate
                ("wp_p-18_radar", 2), // P-18 radar
                ("wp_skr_krivak2", 1), // Krivak II frigate
                ("wp_mig-25pd", 4), // MiG-25PD
                ("wp_tu-22m2", 1), // Tu-22M2 missile bomber
            } },
        new() { Doctrine = "Eastern Atlantic anti-submarine", Bloc = "East", Value = 3000, Note = "A first Victor III, a Kilo, more escorts and Backfire bombers",
            Units = new[]
            {
                ("wp_mig-23mld", 8), // MiG-23MLD
                ("wp_p-14_radar", 1), // P-14 radar
                ("wp_sam_site_sa-11_small", 3), // SA-11 battery
                ("wp_sam_site_sa-3", 1), // SA-3 site
                ("wp_ssn_victor3", 1), // Victor III submarine
                ("wp_ss_tango", 2), // Tango submarine
                ("wp_ss_kilo", 1), // Kilo submarine
                ("wp_il-38", 8), // Il-38 patrol aircraft
                ("wp_tu-142m", 3), // Tu-142M patrol aircraft
                ("wp_mi-14", 8), // Mi-14 helicopter
                ("wp_asc_rubezh", 5), // Rubezh shore battery
                ("wp_msc_kondor", 3), // Kondor I minesweeper
                ("wp_vt_boris_chilikin", 1), // Boris Chilikin oiler
                ("wp_tu-16k", 8), // Tu-16K missile bomber
                ("wp_tu-16p", 3), // Tu-16P jammer
                ("wp_tu-22m2", 3), // Tu-22M2 missile bomber
                ("wp_skr_krivak1", 2), // Krivak I frigate
                ("wp_p-18_radar", 2), // P-18 radar
                ("wp_skr_krivak2", 1), // Krivak II frigate
                ("wp_mig-25pd", 4), // MiG-25PD
            } },
        new() { Doctrine = "Eastern Atlantic anti-submarine", Bloc = "East", Value = 4500, Note = "A dense barrier and escort groups for two convoys; no carrier yet",
            Units = new[]
            {
                ("wp_mig-23mld", 11), // MiG-23MLD
                ("wp_p-14_radar", 2), // P-14 radar
                ("wp_sam_site_sa-11_small", 3), // SA-11 battery
                ("wp_sam_site_sa-3", 1), // SA-3 site
                ("wp_ssn_victor3", 3), // Victor III submarine
                ("wp_ss_tango", 2), // Tango submarine
                ("wp_ss_kilo", 3), // Kilo submarine
                ("wp_il-38", 10), // Il-38 patrol aircraft
                ("wp_tu-142m", 5), // Tu-142M patrol aircraft
                ("wp_mi-14", 10), // Mi-14 helicopter
                ("wp_asc_rubezh", 6), // Rubezh shore battery
                ("wp_msc_kondor", 4), // Kondor I minesweeper
                ("wp_vt_boris_chilikin", 1), // Boris Chilikin oiler
                ("wp_tu-16k", 10), // Tu-16K missile bomber
                ("wp_tu-16p", 3), // Tu-16P jammer
                ("wp_tu-22m2", 4), // Tu-22M2 missile bomber
                ("wp_skr_krivak1", 3), // Krivak I frigate
                ("wp_p-18_radar", 3), // P-18 radar
                ("wp_skr_krivak2", 2), // Krivak II frigate
                ("wp_mig-25pd", 5), // MiG-25PD
            } },
        new() { Doctrine = "Eastern Atlantic anti-submarine", Bloc = "East", Value = 6000, Note = "An anti-submarine helicopter cruiser joins, guarded by a Kara",
            Units = new[]
            {
                ("wp_mig-23mld", 11), // MiG-23MLD
                ("wp_p-14_radar", 2), // P-14 radar
                ("wp_sam_site_sa-11_small", 3), // SA-11 battery
                ("wp_sam_site_sa-3", 2), // SA-3 site
                ("wp_ssn_victor3", 3), // Victor III submarine
                ("wp_ss_tango", 2), // Tango submarine
                ("wp_ss_kilo", 3), // Kilo submarine
                ("wp_il-38", 12), // Il-38 patrol aircraft
                ("wp_tu-142m", 5), // Tu-142M patrol aircraft
                ("wp_mi-14", 10), // Mi-14 helicopter
                ("wp_asc_rubezh", 6), // Rubezh shore battery
                ("wp_msc_kondor", 4), // Kondor I minesweeper
                ("wp_vt_boris_chilikin", 1), // Boris Chilikin oiler
                ("wp_tu-16k", 10), // Tu-16K missile bomber
                ("wp_tu-16p", 3), // Tu-16P jammer
                ("wp_pkr_moskva", 1), // Moskva helicopter cruiser
                ("wp_ka-27", 4), // Ka-27 helicopter
                ("wp_bpk_kara", 1), // Kara cruiser
                ("wp_tu-22m2", 4), // Tu-22M2 missile bomber
                ("wp_skr_krivak1", 3), // Krivak I frigate
                ("wp_p-18_radar", 3), // P-18 radar
                ("wp_skr_krivak2", 2), // Krivak II frigate
                ("wp_mig-25pd", 5), // MiG-25PD
            } },
        new() { Doctrine = "Eastern Atlantic anti-submarine", Bloc = "East", Value = 9000, Note = "Two helicopter cruiser groups",
            Units = new[]
            {
                ("wp_mig-23mld", 14), // MiG-23MLD
                ("wp_p-14_radar", 2), // P-14 radar
                ("wp_sam_site_sa-11_small", 4), // SA-11 battery
                ("wp_sam_site_sa-3", 2), // SA-3 site
                ("wp_sam_site_sa-10", 1), // SA-10 site
                ("wp_ssn_victor3", 6), // Victor III submarine
                ("wp_ss_tango", 2), // Tango submarine
                ("wp_ss_kilo", 4), // Kilo submarine
                ("wp_il-38", 14), // Il-38 patrol aircraft
                ("wp_tu-142m", 7), // Tu-142M patrol aircraft
                ("wp_mi-14", 10), // Mi-14 helicopter
                ("wp_asc_rubezh", 6), // Rubezh shore battery
                ("wp_msc_kondor", 5), // Kondor I minesweeper
                ("wp_vt_boris_chilikin", 2), // Boris Chilikin oiler
                ("wp_tu-16k", 12), // Tu-16K missile bomber
                ("wp_tu-16p", 3), // Tu-16P jammer
                ("wp_pkr_moskva", 2), // Moskva helicopter cruiser
                ("wp_ka-27", 20), // Ka-27 helicopter
                ("wp_bpk_kara", 1), // Kara cruiser
                ("wp_bpk_udaloy", 1), // Udaloy destroyer
                ("wp_tu-22m2", 5), // Tu-22M2 missile bomber
                ("wp_skr_krivak1", 3), // Krivak I frigate
                ("wp_p-18_radar", 4), // P-18 radar
                ("wp_skr_krivak2", 3), // Krivak II frigate
                ("wp_mig-25pd", 6), // MiG-25PD
            } },
        new() { Doctrine = "Eastern Atlantic anti-submarine", Bloc = "East", Value = 12000, Note = "Two helicopter cruiser groups, a dense barrier and many escorts",
            Units = new[]
            {
                ("wp_mig-23mld", 16), // MiG-23MLD
                ("wp_p-14_radar", 3), // P-14 radar
                ("wp_sam_site_sa-11_small", 4), // SA-11 battery
                ("wp_sam_site_sa-3", 2), // SA-3 site
                ("wp_sam_site_sa-10", 1), // SA-10 site
                ("wp_ssn_victor3", 7), // Victor III submarine
                ("wp_ss_tango", 2), // Tango submarine
                ("wp_ss_kilo", 5), // Kilo submarine
                ("wp_il-38", 16), // Il-38 patrol aircraft
                ("wp_tu-142m", 9), // Tu-142M patrol aircraft
                ("wp_mi-14", 10), // Mi-14 helicopter
                ("wp_asc_rubezh", 6), // Rubezh shore battery
                ("wp_msc_kondor", 6), // Kondor I minesweeper
                ("wp_vt_boris_chilikin", 3), // Boris Chilikin oiler
                ("wp_tu-16k", 12), // Tu-16K missile bomber
                ("wp_tu-16p", 3), // Tu-16P jammer
                ("wp_pkr_moskva", 2), // Moskva helicopter cruiser
                ("wp_ka-27", 28), // Ka-27 helicopter
                ("wp_bpk_kara", 2), // Kara cruiser
                ("wp_bpk_udaloy", 3), // Udaloy destroyer
                ("wp_tu-22m2", 6), // Tu-22M2 missile bomber
                ("wp_skr_krivak1", 4), // Krivak I frigate
                ("wp_p-18_radar", 4), // P-18 radar
                ("wp_skr_krivak2", 4), // Krivak II frigate
                ("wp_mig-25pd", 8), // MiG-25PD
            } },
        new() { Doctrine = "Baltic approaches", Bloc = "West", Value = 1500, Note = "Hetz boats, Baltic submarines, Kurnass fighter-bombers under F-14 cover, shore missiles and the scouts to aim them",
            Units = new[]
            {
                ("iriaf_f-14a", 4), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 1), // E-2C Hawkeye
                ("usa_radar_tps-43", 1), // TPS-43 radar
                ("nato_sam_skyguard", 2), // Skyguard missile system
                ("iaf_f-4e_kurnass", 9), // F-4E Kurnass
                ("ins_ptg_hetz", 5), // Hetz missile boat
                ("fgs_ss_type_206", 5), // Type 206 submarine
                ("raaf_f-111c", 2), // F-111C
                ("arg_itb_exocet", 6), // Exocet shore launcher
                ("usn_eka-3b", 3), // EKA-3B Skywarrior
                ("raaf_searchmaster_l", 2), // Searchmaster L
                ("rn_nimrod_mr2", 1), // Nimrod MR2
                ("rn_lynx_has2", 1), // Lynx
                ("usn_sh-3h", 4), // SH-3H Sea King
                ("usn_msc_adjutant", 4), // Adjutant minesweeper
            } },
        new() { Doctrine = "Baltic approaches", Bloc = "West", Value = 3000, Note = "More of each, and a Nike Hercules site",
            Units = new[]
            {
                ("iriaf_f-14a", 5), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 2), // E-2C Hawkeye
                ("usa_radar_tps-43", 2), // TPS-43 radar
                ("nato_sam_skyguard", 4), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("iaf_f-4e_kurnass", 11), // F-4E Kurnass
                ("ins_ptg_hetz", 9), // Hetz missile boat
                ("fgs_ss_type_206", 7), // Type 206 submarine
                ("raaf_f-111c", 5), // F-111C
                ("arg_itb_exocet", 12), // Exocet shore launcher
                ("raaf_searchmaster_l", 4), // Searchmaster L
                ("rn_nimrod_mr2", 2), // Nimrod MR2
                ("rn_lynx_has2", 4), // Lynx
                ("usn_sh-3h", 6), // SH-3H Sea King
                ("usn_msc_adjutant", 6), // Adjutant minesweeper
                ("usn_ea-6b", 3), // EA-6B Prowler
            } },
        new() { Doctrine = "Baltic approaches", Bloc = "West", Value = 4500, Note = "Type 209 submarines to lay mines, and EA-6B jammers",
            Units = new[]
            {
                ("iriaf_f-14a", 8), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 2), // E-2C Hawkeye
                ("usa_radar_tps-43", 2), // TPS-43 radar
                ("nato_sam_skyguard", 6), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("iaf_f-4e_kurnass", 18), // F-4E Kurnass
                ("ins_ptg_hetz", 14), // Hetz missile boat
                ("fgs_ss_type_206", 12), // Type 206 submarine
                ("raaf_f-111c", 8), // F-111C
                ("arg_itb_exocet", 12), // Exocet shore launcher
                ("usn_ea-6b", 3), // EA-6B Prowler
                ("raaf_searchmaster_l", 6), // Searchmaster L
                ("rn_nimrod_mr2", 3), // Nimrod MR2
                ("rn_lynx_has2", 6), // Lynx
                ("usn_sh-3h", 8), // SH-3H Sea King
                ("usn_msc_adjutant", 8), // Adjutant minesweeper
                ("fgs_ss_type_209-1200", 2), // Type 209 submarine
            } },
        new() { Doctrine = "Baltic approaches", Bloc = "West", Value = 6000, Note = "A larger strike force",
            Units = new[]
            {
                ("iriaf_f-14a", 11), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 2), // E-2C Hawkeye
                ("usa_radar_tps-43", 3), // TPS-43 radar
                ("nato_sam_skyguard", 8), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("iaf_f-4e_kurnass", 22), // F-4E Kurnass
                ("ins_ptg_hetz", 19), // Hetz missile boat
                ("fgs_ss_type_206", 16), // Type 206 submarine
                ("raaf_f-111c", 10), // F-111C
                ("arg_itb_exocet", 16), // Exocet shore launcher
                ("usn_ea-6b", 4), // EA-6B Prowler
                ("raaf_searchmaster_l", 6), // Searchmaster L
                ("rn_nimrod_mr2", 4), // Nimrod MR2
                ("rn_lynx_has2", 8), // Lynx
                ("usn_sh-3h", 10), // SH-3H Sea King
                ("usn_msc_adjutant", 10), // Adjutant minesweeper
                ("fgs_ss_type_209-1200", 4), // Type 209 submarine
            } },
        new() { Doctrine = "Baltic approaches", Bloc = "West", Value = 9000, Note = "Air-defence destroyers join",
            Units = new[]
            {
                ("iriaf_f-14a", 15), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 3), // E-2C Hawkeye
                ("usa_radar_tps-43", 4), // TPS-43 radar
                ("nato_sam_skyguard", 10), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 2), // Nike Hercules battery
                ("iaf_f-4e_kurnass", 26), // F-4E Kurnass
                ("ins_ptg_hetz", 29), // Hetz missile boat
                ("fgs_ss_type_206", 20), // Type 206 submarine
                ("raaf_f-111c", 16), // F-111C
                ("arg_itb_exocet", 20), // Exocet shore launcher
                ("usn_ea-6b", 4), // EA-6B Prowler
                ("raaf_searchmaster_l", 8), // Searchmaster L
                ("rn_nimrod_mr2", 6), // Nimrod MR2
                ("rn_lynx_has2", 10), // Lynx
                ("usn_sh-3h", 14), // SH-3H Sea King
                ("usn_msc_adjutant", 12), // Adjutant minesweeper
                ("usn_ddg_adams_late", 2), // Adams late destroyer
                ("fgs_ss_type_209-1200", 6), // Type 209 submarine
            } },
        new() { Doctrine = "Baltic approaches", Bloc = "West", Value = 12000, Note = "The full coastal defence",
            Units = new[]
            {
                ("iriaf_f-14a", 20), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 3), // E-2C Hawkeye
                ("usa_radar_tps-43", 4), // TPS-43 radar
                ("nato_sam_skyguard", 12), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 2), // Nike Hercules battery
                ("iaf_f-4e_kurnass", 30), // F-4E Kurnass
                ("ins_ptg_hetz", 37), // Hetz missile boat
                ("fgs_ss_type_206", 24), // Type 206 submarine
                ("raaf_f-111c", 22), // F-111C
                ("arg_itb_exocet", 24), // Exocet shore launcher
                ("usn_ea-6b", 8), // EA-6B Prowler
                ("raaf_searchmaster_l", 10), // Searchmaster L
                ("rn_nimrod_mr2", 10), // Nimrod MR2
                ("rn_lynx_has2", 12), // Lynx
                ("usn_sh-3h", 18), // SH-3H Sea King
                ("usn_msc_adjutant", 14), // Adjutant minesweeper
                ("usn_ddg_adams_late", 3), // Adams late destroyer
                ("fgs_ss_type_209-1200", 11), // Type 209 submarine
            } },
        new() { Doctrine = "Baltic approaches", Bloc = "East", Value = 1500, Note = "Missile boats, Kilos, strike aircraft and shore missiles, under MiG-23s and missile sites",
            Units = new[]
            {
                ("wp_mig-23mld", 6), // MiG-23MLD
                ("wp_p-14_radar", 1), // P-14 radar
                ("wp_sam_site_sa-11_small", 2), // SA-11 battery
                ("wp_sam_site_sa-3", 1), // SA-3 site
                ("wp_cross_slot", 1), // Cross Slot radar
                ("wp_ptg_tarantul", 4), // Tarantul missile corvette
                ("wp_mrk_nanuchka", 3), // Nanuchka missile corvette
                ("wp_ss_kilo", 2), // Kilo submarine
                ("wp_su-24m", 1), // Su-24M
                ("wp_asc_rubezh", 4), // Rubezh shore battery
                ("wp_tu-16p", 3), // Tu-16P jammer
                ("wp_tu-95rt", 1), // Tu-95RT scout
                ("wp_il-38", 2), // Il-38 patrol aircraft
                ("wp_mi-14", 4), // Mi-14 helicopter
                ("wp_msc_kondor", 6), // Kondor I minesweeper
                ("wp_mpk_grisha3", 2), // Grisha III corvette
                ("wp_p-18_radar", 2), // P-18 radar
                ("wp_mig-25pd", 4), // MiG-25PD
            } },
        new() { Doctrine = "Baltic approaches", Bloc = "East", Value = 3000, Note = "More of each; Tu-16 missile bombers and Redut batteries for reach",
            Units = new[]
            {
                ("wp_mig-23mld", 10), // MiG-23MLD
                ("wp_p-14_radar", 1), // P-14 radar
                ("wp_sam_site_sa-11_small", 3), // SA-11 battery
                ("wp_sam_site_sa-3", 1), // SA-3 site
                ("wp_cross_slot", 2), // Cross Slot radar
                ("wp_ptg_tarantul", 7), // Tarantul missile corvette
                ("wp_mrk_nanuchka", 5), // Nanuchka missile corvette
                ("wp_ss_kilo", 3), // Kilo submarine
                ("wp_su-24m", 10), // Su-24M
                ("wp_tu-16k", 4), // Tu-16K missile bomber
                ("wp_asc_rubezh", 6), // Rubezh shore battery
                ("wp_asc_redut", 4), // Redut shore launcher
                ("wp_tu-16p", 3), // Tu-16P jammer
                ("wp_tu-95rt", 1), // Tu-95RT scout
                ("wp_il-38", 2), // Il-38 patrol aircraft
                ("wp_mi-14", 7), // Mi-14 helicopter
                ("wp_msc_kondor", 8), // Kondor I minesweeper
                ("wp_mpk_grisha3", 2), // Grisha III corvette
                ("wp_p-18_radar", 2), // P-18 radar
                ("wp_mig-25pd", 5), // MiG-25PD
            } },
        new() { Doctrine = "Baltic approaches", Bloc = "East", Value = 4500, Note = "More of each",
            Units = new[]
            {
                ("wp_mig-23mld", 14), // MiG-23MLD
                ("wp_p-14_radar", 2), // P-14 radar
                ("wp_sam_site_sa-11_small", 6), // SA-11 battery
                ("wp_sam_site_sa-3", 2), // SA-3 site
                ("wp_cross_slot", 2), // Cross Slot radar
                ("wp_ptg_tarantul", 10), // Tarantul missile corvette
                ("wp_mrk_nanuchka", 9), // Nanuchka missile corvette
                ("wp_ss_kilo", 5), // Kilo submarine
                ("wp_su-24m", 18), // Su-24M
                ("wp_tu-16k", 6), // Tu-16K missile bomber
                ("wp_asc_rubezh", 8), // Rubezh shore battery
                ("wp_asc_redut", 6), // Redut shore launcher
                ("wp_tu-16p", 4), // Tu-16P jammer
                ("wp_tu-95rt", 2), // Tu-95RT scout
                ("wp_il-38", 3), // Il-38 patrol aircraft
                ("wp_mi-14", 10), // Mi-14 helicopter
                ("wp_msc_kondor", 10), // Kondor I minesweeper
                ("wp_mpk_grisha3", 2), // Grisha III corvette
                ("wp_p-18_radar", 3), // P-18 radar
                ("wp_mig-25pd", 6), // MiG-25PD
            } },
        new() { Doctrine = "Baltic approaches", Bloc = "East", Value = 6000, Note = "A larger strike force and an SA-10 site",
            Units = new[]
            {
                ("wp_mig-23mld", 16), // MiG-23MLD
                ("wp_p-14_radar", 2), // P-14 radar
                ("wp_sam_site_sa-11_small", 7), // SA-11 battery
                ("wp_sam_site_sa-3", 2), // SA-3 site
                ("wp_sam_site_sa-10", 1), // SA-10 site
                ("wp_cross_slot", 3), // Cross Slot radar
                ("wp_ptg_tarantul", 12), // Tarantul missile corvette
                ("wp_mrk_nanuchka", 13), // Nanuchka missile corvette
                ("wp_ss_kilo", 9), // Kilo submarine
                ("wp_su-24m", 24), // Su-24M
                ("wp_tu-16k", 8), // Tu-16K missile bomber
                ("wp_asc_rubezh", 10), // Rubezh shore battery
                ("wp_asc_redut", 7), // Redut shore launcher
                ("wp_tu-16p", 4), // Tu-16P jammer
                ("wp_tu-95rt", 4), // Tu-95RT scout
                ("wp_il-38", 4), // Il-38 patrol aircraft
                ("wp_mi-14", 12), // Mi-14 helicopter
                ("wp_msc_kondor", 12), // Kondor I minesweeper
                ("wp_mpk_grisha3", 2), // Grisha III corvette
                ("wp_p-18_radar", 3), // P-18 radar
                ("wp_mig-25pd", 8), // MiG-25PD
            } },
        new() { Doctrine = "Baltic approaches", Bloc = "East", Value = 9000, Note = "Air-defence destroyers join",
            Units = new[]
            {
                ("wp_mig-23mld", 24), // MiG-23MLD
                ("wp_p-14_radar", 3), // P-14 radar
                ("wp_sam_site_sa-11_small", 10), // SA-11 battery
                ("wp_sam_site_sa-3", 3), // SA-3 site
                ("wp_sam_site_sa-10", 2), // SA-10 site
                ("wp_cross_slot", 4), // Cross Slot radar
                ("wp_ptg_tarantul", 16), // Tarantul missile corvette
                ("wp_mrk_nanuchka", 19), // Nanuchka missile corvette
                ("wp_ss_kilo", 12), // Kilo submarine
                ("wp_su-24m", 36), // Su-24M
                ("wp_tu-16k", 12), // Tu-16K missile bomber
                ("wp_asc_rubezh", 12), // Rubezh shore battery
                ("wp_asc_redut", 11), // Redut shore launcher
                ("wp_tu-16p", 6), // Tu-16P jammer
                ("wp_tu-95rt", 4), // Tu-95RT scout
                ("wp_il-38", 6), // Il-38 patrol aircraft
                ("wp_mi-14", 14), // Mi-14 helicopter
                ("wp_msc_kondor", 14), // Kondor I minesweeper
                ("wp_mpk_grisha3", 3), // Grisha III corvette
                ("wp_bpk_kashin_mod", 2), // Modified Kashin destroyer
                ("wp_p-18_radar", 4), // P-18 radar
                ("wp_mig-25pd", 12), // MiG-25PD
            } },
        new() { Doctrine = "Baltic approaches", Bloc = "East", Value = 12000, Note = "The full coastal defence",
            Units = new[]
            {
                ("wp_mig-23mld", 32), // MiG-23MLD
                ("wp_p-14_radar", 3), // P-14 radar
                ("wp_sam_site_sa-11_small", 14), // SA-11 battery
                ("wp_sam_site_sa-3", 3), // SA-3 site
                ("wp_sam_site_sa-10", 3), // SA-10 site
                ("wp_cross_slot", 4), // Cross Slot radar
                ("wp_ptg_tarantul", 20), // Tarantul missile corvette
                ("wp_mrk_nanuchka", 27), // Nanuchka missile corvette
                ("wp_ss_kilo", 16), // Kilo submarine
                ("wp_su-24m", 46), // Su-24M
                ("wp_tu-16k", 14), // Tu-16K missile bomber
                ("wp_asc_rubezh", 14), // Rubezh shore battery
                ("wp_asc_redut", 14), // Redut shore launcher
                ("wp_tu-16p", 6), // Tu-16P jammer
                ("wp_tu-95rt", 4), // Tu-95RT scout
                ("wp_il-38", 8), // Il-38 patrol aircraft
                ("wp_mi-14", 16), // Mi-14 helicopter
                ("wp_msc_kondor", 16), // Kondor I minesweeper
                ("wp_mpk_grisha3", 4), // Grisha III corvette
                ("wp_bpk_kashin_mod", 4), // Modified Kashin destroyer
                ("wp_p-18_radar", 4), // P-18 radar
                ("wp_mig-25pd", 16), // MiG-25PD
            } },
        new() { Doctrine = "Electronic missile-boat war", Bloc = "West", Value = 1500, Note = "Two flotillas of Hetz missile boats under Kurnass and F-14 cover, with jammers and helicopters",
            Units = new[]
            {
                ("iriaf_f-14a", 3), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 1), // E-2C Hawkeye
                ("usa_radar_tps-43", 1), // TPS-43 radar
                ("nato_sam_skyguard", 2), // Skyguard missile system
                ("iaf_f-4e_kurnass", 5), // F-4E Kurnass
                ("ins_ptg_hetz", 8), // Hetz missile boat
                ("fgs_ss_type_206", 2), // Type 206 submarine
                ("usn_eka-3b", 3), // EKA-3B Skywarrior
                ("rn_nimrod_mr2", 2), // Nimrod MR2
                ("rn_lynx_has2", 4), // Lynx
                ("usn_sh-3h", 4), // SH-3H Sea King
                ("arg_itb_exocet", 4), // Exocet shore launcher
                ("usn_msc_adjutant", 3), // Adjutant minesweeper
                ("usn_a-6e", 1), // A-6E Intruder
            } },
        new() { Doctrine = "Electronic missile-boat war", Bloc = "West", Value = 3000, Note = "Three flotillas and a Nike Hercules site",
            Units = new[]
            {
                ("iriaf_f-14a", 4), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 2), // E-2C Hawkeye
                ("usa_radar_tps-43", 1), // TPS-43 radar
                ("nato_sam_skyguard", 3), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("iaf_f-4e_kurnass", 9), // F-4E Kurnass
                ("ins_ptg_hetz", 14), // Hetz missile boat
                ("fgs_ss_type_206", 3), // Type 206 submarine
                ("rn_nimrod_mr2", 4), // Nimrod MR2
                ("rn_lynx_has2", 6), // Lynx
                ("usn_sh-3h", 6), // SH-3H Sea King
                ("arg_itb_exocet", 8), // Exocet shore launcher
                ("usn_msc_adjutant", 4), // Adjutant minesweeper
                ("usn_ea-6b", 3), // EA-6B Prowler
                ("usn_a-6e", 1), // A-6E Intruder
            } },
        new() { Doctrine = "Electronic missile-boat war", Bloc = "West", Value = 4500, Note = "Four flotillas, EA-6B jammers and A-6E strike aircraft",
            Units = new[]
            {
                ("iriaf_f-14a", 8), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 2), // E-2C Hawkeye
                ("usa_radar_tps-43", 2), // TPS-43 radar
                ("nato_sam_skyguard", 4), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("iaf_f-4e_kurnass", 13), // F-4E Kurnass
                ("ins_ptg_hetz", 22), // Hetz missile boat
                ("fgs_ss_type_206", 4), // Type 206 submarine
                ("usn_ea-6b", 3), // EA-6B Prowler
                ("usn_a-6e", 6), // A-6E Intruder
                ("rn_nimrod_mr2", 4), // Nimrod MR2
                ("rn_lynx_has2", 8), // Lynx
                ("usn_sh-3h", 8), // SH-3H Sea King
                ("arg_itb_exocet", 8), // Exocet shore launcher
                ("usn_msc_adjutant", 5), // Adjutant minesweeper
            } },
        new() { Doctrine = "Electronic missile-boat war", Bloc = "West", Value = 6000, Note = "Six flotillas",
            Units = new[]
            {
                ("iriaf_f-14a", 10), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 2), // E-2C Hawkeye
                ("usa_radar_tps-43", 2), // TPS-43 radar
                ("nato_sam_skyguard", 6), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("iaf_f-4e_kurnass", 18), // F-4E Kurnass
                ("ins_ptg_hetz", 31), // Hetz missile boat
                ("fgs_ss_type_206", 6), // Type 206 submarine
                ("usn_ea-6b", 4), // EA-6B Prowler
                ("usn_a-6e", 8), // A-6E Intruder
                ("rn_nimrod_mr2", 6), // Nimrod MR2
                ("rn_lynx_has2", 10), // Lynx
                ("usn_sh-3h", 10), // SH-3H Sea King
                ("arg_itb_exocet", 10), // Exocet shore launcher
                ("usn_msc_adjutant", 6), // Adjutant minesweeper
            } },
        new() { Doctrine = "Electronic missile-boat war", Bloc = "West", Value = 9000, Note = "Eight flotillas",
            Units = new[]
            {
                ("iriaf_f-14a", 17), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 3), // E-2C Hawkeye
                ("usa_radar_tps-43", 3), // TPS-43 radar
                ("nato_sam_skyguard", 8), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 1), // Nike Hercules battery
                ("iaf_f-4e_kurnass", 26), // F-4E Kurnass
                ("ins_ptg_hetz", 46), // Hetz missile boat
                ("fgs_ss_type_206", 8), // Type 206 submarine
                ("usn_ea-6b", 6), // EA-6B Prowler
                ("usn_a-6e", 15), // A-6E Intruder
                ("rn_nimrod_mr2", 10), // Nimrod MR2
                ("rn_lynx_has2", 12), // Lynx
                ("usn_sh-3h", 12), // SH-3H Sea King
                ("arg_itb_exocet", 12), // Exocet shore launcher
                ("usn_msc_adjutant", 8), // Adjutant minesweeper
            } },
        new() { Doctrine = "Electronic missile-boat war", Bloc = "West", Value = 12000, Note = "Ten flotillas",
            Units = new[]
            {
                ("iriaf_f-14a", 24), // F-14A Tomcat (Iranian)
                ("usn_e-2c", 5), // E-2C Hawkeye
                ("usa_radar_tps-43", 3), // TPS-43 radar
                ("nato_sam_skyguard", 10), // Skyguard missile system
                ("usa_sam_site_nike_hercules", 2), // Nike Hercules battery
                ("iaf_f-4e_kurnass", 32), // F-4E Kurnass
                ("ins_ptg_hetz", 57), // Hetz missile boat
                ("fgs_ss_type_206", 12), // Type 206 submarine
                ("usn_ea-6b", 8), // EA-6B Prowler
                ("usn_a-6e", 21), // A-6E Intruder
                ("rn_nimrod_mr2", 12), // Nimrod MR2
                ("rn_lynx_has2", 16), // Lynx
                ("usn_sh-3h", 14), // SH-3H Sea King
                ("arg_itb_exocet", 16), // Exocet shore launcher
                ("usn_msc_adjutant", 10), // Adjutant minesweeper
            } },
        new() { Doctrine = "Electronic missile-boat war", Bloc = "East", Value = 1500, Note = "Two flotillas of missile boats under MiG-23 cover, with Tu-16 missile bombers, jammers and helicopters",
            Units = new[]
            {
                ("wp_mig-23mld", 7), // MiG-23MLD
                ("wp_p-14_radar", 1), // P-14 radar
                ("wp_sam_site_sa-11_small", 2), // SA-11 battery
                ("wp_sam_site_sa-3", 1), // SA-3 site
                ("wp_ptg_tarantul", 4), // Tarantul missile corvette
                ("wp_mrk_nanuchka", 6), // Nanuchka missile corvette
                ("wp_ss_kilo", 1), // Kilo submarine
                ("wp_tu-16p", 3), // Tu-16P jammer
                ("wp_tu-16k", 2), // Tu-16K missile bomber
                ("wp_tu-95rt", 1), // Tu-95RT scout
                ("wp_il-38", 2), // Il-38 patrol aircraft
                ("wp_mi-14", 6), // Mi-14 helicopter
                ("wp_asc_rubezh", 2), // Rubezh shore battery
                ("wp_msc_kondor", 3), // Kondor I minesweeper
                ("wp_mpk_grisha3", 2), // Grisha III corvette
                ("wp_p-18_radar", 2), // P-18 radar
                ("wp_mig-25pd", 3), // MiG-25PD
            } },
        new() { Doctrine = "Electronic missile-boat war", Bloc = "East", Value = 3000, Note = "Three flotillas, more of them Nanuchkas, and Backfire bombers",
            Units = new[]
            {
                ("wp_mig-23mld", 10), // MiG-23MLD
                ("wp_p-14_radar", 1), // P-14 radar
                ("wp_sam_site_sa-11_small", 2), // SA-11 battery
                ("wp_sam_site_sa-3", 1), // SA-3 site
                ("wp_ptg_tarantul", 5), // Tarantul missile corvette
                ("wp_mrk_nanuchka", 12), // Nanuchka missile corvette
                ("wp_ss_kilo", 2), // Kilo submarine
                ("wp_tu-16p", 4), // Tu-16P jammer
                ("wp_tu-16k", 2), // Tu-16K missile bomber
                ("wp_tu-22m2", 3), // Tu-22M2 missile bomber
                ("wp_tu-95rt", 2), // Tu-95RT scout
                ("wp_il-38", 3), // Il-38 patrol aircraft
                ("wp_mi-14", 8), // Mi-14 helicopter
                ("wp_asc_rubezh", 4), // Rubezh shore battery
                ("wp_msc_kondor", 4), // Kondor I minesweeper
                ("wp_mpk_grisha3", 2), // Grisha III corvette
                ("wp_p-18_radar", 2), // P-18 radar
                ("wp_mig-25pd", 5), // MiG-25PD
            } },
        new() { Doctrine = "Electronic missile-boat war", Bloc = "East", Value = 4500, Note = "Four flotillas",
            Units = new[]
            {
                ("wp_mig-23mld", 15), // MiG-23MLD
                ("wp_p-14_radar", 2), // P-14 radar
                ("wp_sam_site_sa-11_small", 3), // SA-11 battery
                ("wp_sam_site_sa-3", 1), // SA-3 site
                ("wp_ptg_tarantul", 8), // Tarantul missile corvette
                ("wp_mrk_nanuchka", 19), // Nanuchka missile corvette
                ("wp_ss_kilo", 3), // Kilo submarine
                ("wp_tu-16p", 6), // Tu-16P jammer
                ("wp_tu-16k", 4), // Tu-16K missile bomber
                ("wp_tu-22m2", 5), // Tu-22M2 missile bomber
                ("wp_tu-95rt", 2), // Tu-95RT scout
                ("wp_il-38", 4), // Il-38 patrol aircraft
                ("wp_mi-14", 10), // Mi-14 helicopter
                ("wp_asc_rubezh", 6), // Rubezh shore battery
                ("wp_asc_redut", 2), // Redut shore launcher
                ("wp_msc_kondor", 5), // Kondor I minesweeper
                ("wp_mpk_grisha3", 3), // Grisha III corvette
                ("wp_p-18_radar", 3), // P-18 radar
                ("wp_mig-25pd", 8), // MiG-25PD
            } },
        new() { Doctrine = "Electronic missile-boat war", Bloc = "East", Value = 6000, Note = "Six flotillas",
            Units = new[]
            {
                ("wp_mig-23mld", 19), // MiG-23MLD
                ("wp_p-14_radar", 2), // P-14 radar
                ("wp_sam_site_sa-11_small", 4), // SA-11 battery
                ("wp_sam_site_sa-3", 2), // SA-3 site
                ("wp_ptg_tarantul", 10), // Tarantul missile corvette
                ("wp_mrk_nanuchka", 25), // Nanuchka missile corvette
                ("wp_ss_kilo", 5), // Kilo submarine
                ("wp_tu-16p", 8), // Tu-16P jammer
                ("wp_tu-16k", 6), // Tu-16K missile bomber
                ("wp_tu-22m2", 7), // Tu-22M2 missile bomber
                ("wp_tu-95rt", 3), // Tu-95RT scout
                ("wp_il-38", 5), // Il-38 patrol aircraft
                ("wp_mi-14", 12), // Mi-14 helicopter
                ("wp_asc_rubezh", 8), // Rubezh shore battery
                ("wp_asc_redut", 3), // Redut shore launcher
                ("wp_msc_kondor", 6), // Kondor I minesweeper
                ("wp_mpk_grisha3", 5), // Grisha III corvette
                ("wp_p-18_radar", 3), // P-18 radar
                ("wp_mig-25pd", 10), // MiG-25PD
            } },
        new() { Doctrine = "Electronic missile-boat war", Bloc = "East", Value = 9000, Note = "Eight flotillas",
            Units = new[]
            {
                ("wp_mig-23mld", 27), // MiG-23MLD
                ("wp_p-14_radar", 3), // P-14 radar
                ("wp_sam_site_sa-11_small", 6), // SA-11 battery
                ("wp_sam_site_sa-3", 2), // SA-3 site
                ("wp_sam_site_sa-10", 1), // SA-10 site
                ("wp_ptg_tarantul", 14), // Tarantul missile corvette
                ("wp_mrk_nanuchka", 36), // Nanuchka missile corvette
                ("wp_ss_kilo", 8), // Kilo submarine
                ("wp_tu-16p", 10), // Tu-16P jammer
                ("wp_tu-16k", 8), // Tu-16K missile bomber
                ("wp_tu-22m2", 14), // Tu-22M2 missile bomber
                ("wp_tu-95rt", 4), // Tu-95RT scout
                ("wp_il-38", 6), // Il-38 patrol aircraft
                ("wp_mi-14", 14), // Mi-14 helicopter
                ("wp_asc_rubezh", 10), // Rubezh shore battery
                ("wp_asc_redut", 6), // Redut shore launcher
                ("wp_msc_kondor", 8), // Kondor I minesweeper
                ("wp_mpk_grisha3", 8), // Grisha III corvette
                ("wp_p-18_radar", 4), // P-18 radar
                ("wp_mig-25pd", 15), // MiG-25PD
            } },
        new() { Doctrine = "Electronic missile-boat war", Bloc = "East", Value = 12000, Note = "Ten flotillas",
            Units = new[]
            {
                ("wp_mig-23mld", 34), // MiG-23MLD
                ("wp_p-14_radar", 3), // P-14 radar
                ("wp_sam_site_sa-11_small", 8), // SA-11 battery
                ("wp_sam_site_sa-3", 3), // SA-3 site
                ("wp_sam_site_sa-10", 1), // SA-10 site
                ("wp_ptg_tarantul", 18), // Tarantul missile corvette
                ("wp_mrk_nanuchka", 48), // Nanuchka missile corvette
                ("wp_ss_kilo", 11), // Kilo submarine
                ("wp_tu-16p", 12), // Tu-16P jammer
                ("wp_tu-16k", 10), // Tu-16K missile bomber
                ("wp_tu-22m2", 21), // Tu-22M2 missile bomber
                ("wp_tu-95rt", 4), // Tu-95RT scout
                ("wp_il-38", 8), // Il-38 patrol aircraft
                ("wp_mi-14", 16), // Mi-14 helicopter
                ("wp_asc_rubezh", 12), // Rubezh shore battery
                ("wp_asc_redut", 8), // Redut shore launcher
                ("wp_msc_kondor", 10), // Kondor I minesweeper
                ("wp_mpk_grisha3", 11), // Grisha III corvette
                ("wp_p-18_radar", 4), // P-18 radar
                ("wp_mig-25pd", 19), // MiG-25PD
            } },
        new() { Doctrine = "Landing group", Bloc = "West", Value = 1500, Note = "Round Table landing ships",
            Units = new[]
            {
                ("rn_lsl_roundtable", 2), // Round Table landing ship
            } },
        new() { Doctrine = "Landing group", Bloc = "West", Value = 3000, Note = "Round Table landing ships",
            Units = new[]
            {
                ("rn_lsl_roundtable", 2), // Round Table landing ship
            } },
        new() { Doctrine = "Landing group", Bloc = "West", Value = 4500, Note = "Round Table landing ships",
            Units = new[]
            {
                ("rn_lsl_roundtable", 3), // Round Table landing ship
            } },
        new() { Doctrine = "Landing group", Bloc = "West", Value = 6000, Note = "Round Table landing ships",
            Units = new[]
            {
                ("rn_lsl_roundtable", 3), // Round Table landing ship
            } },
        new() { Doctrine = "Landing group", Bloc = "West", Value = 9000, Note = "Round Table landing ships",
            Units = new[]
            {
                ("rn_lsl_roundtable", 4), // Round Table landing ship
            } },
        new() { Doctrine = "Landing group", Bloc = "West", Value = 12000, Note = "Round Table landing ships",
            Units = new[]
            {
                ("rn_lsl_roundtable", 4), // Round Table landing ship
            } },
        new() { Doctrine = "Landing group", Bloc = "East", Value = 1500, Note = "Alligator landing ships",
            Units = new[]
            {
                ("wp_bdk_alligator", 2), // Alligator landing ship
            } },
        new() { Doctrine = "Landing group", Bloc = "East", Value = 3000, Note = "Alligator landing ships",
            Units = new[]
            {
                ("wp_bdk_alligator", 2), // Alligator landing ship
            } },
        new() { Doctrine = "Landing group", Bloc = "East", Value = 4500, Note = "Alligator landing ships",
            Units = new[]
            {
                ("wp_bdk_alligator", 3), // Alligator landing ship
            } },
        new() { Doctrine = "Landing group", Bloc = "East", Value = 6000, Note = "Alligator landing ships",
            Units = new[]
            {
                ("wp_bdk_alligator", 3), // Alligator landing ship
            } },
        new() { Doctrine = "Landing group", Bloc = "East", Value = 9000, Note = "Alligator landing ships",
            Units = new[]
            {
                ("wp_bdk_alligator", 4), // Alligator landing ship
            } },
        new() { Doctrine = "Landing group", Bloc = "East", Value = 12000, Note = "Alligator landing ships",
            Units = new[]
            {
                ("wp_bdk_alligator", 4), // Alligator landing ship
            } },
    };
}
