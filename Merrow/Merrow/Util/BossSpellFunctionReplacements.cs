using Merrow.Util;
public static class BossSpellFunctionReplacements
{
    /// <summary>
    /// {func_name}
    ///
    /// This function queues the special boss spell animations whenever a corresponding
    /// spell is cast during a boss encounter.
    /// </summary>
    /// <returns></returns>
    public static MapWriteOperation ReplaceAISpellInit()
    {
        return new MapWriteOperation(0x0AE84, new string[]
        {
            "27BDFFD0", // # addiu
			"AFB20028", // # sw
			"AFB10024", // # sw
			"AFB00020", // # sw
			"00808025", // # move
			"00A08825", // # move
			"00C09025", // # move
			"AFBF002C", // # sw
			"96420000", // # lhu
			"304E8000", // # andi
			"11C00012", // # beqz
			"01C01025", // # move
			"960F0090", // # lhu
			"02202025", // # move
			"00002825", // # move
			"31F80040", // # andi
			"1300000C", // # beqz
			"24060001", // # li
			"A6000000", // # sh
			"24190001", // # li
			"24080001", // # li
			"AFA80014", // # sw
			"AFB90010", // # sw
			"0C00762C", // # jal
			"00003825", // # move
			"0C0074D6", // # jal
			"02202025", // # move
			"10000031", // # b
			"8FBF002C", // # lw
			"10400004", // # beqz
			"240E0001", // # li
			"24090005", // # li
			"10000003", // # b
			"A6090000", // # sh
			"240A0004", // # li
			"A60A0000", // # sh
			"960C0008", // # lhu
			"A6000006", // # sh
			"964B0004", // # lhu
			"318DFFF7", // # andi
			"A60D0008", // # sh
			"A60B0002", // # sh
			"3C028008", // # lui
			"2442BAB8", // # addiu
			"A62E0060", // # sh
			"C448001C", // # lwc1
			"C4440014", // # lwc1
			"C62A0008", // # lwc1
			"C6260000", // # lwc1
			"460A4381", // # sub.s
			"0C008C84", // # jal
			"46062301", // # sub.s
			"E6200010", // # swc1
			"8642000A", // # lh
			"2401FFFF", // # li
			"02202025", // # move
			"14410003", // # bne
			"24060001", // # li
			"10000002", // # b
			"00003825", // # move
			"00403825", // # move
			"86450008", // # lh
			"240F0001", // # li
			"24180001", // # li
			"AFB80014", // # sw
			"0C00762C", // # jal
			"AFAF0010", // # sw
			"96440004", // # lhu
			"02202825", // # move
			"0C00503B", // # jal
			"2484000F", // # addiu
			"86190002", // # lh
			"24080001", // # li
			"17200003", // # bnezl
			"8FBF002C", // # lw
			"A6080002", // # sh
			"8FBF002C", // # lw
			"8FB00020", // # lw
			"8FB10024", // # lw
			"8FB20028", // # lw
			"03E00008", // # jr
			"27BD0030", // # addiu
		});
    }
    /// <summary>
    /// {func_name}
    ///
    /// This function updates the state machine for processing the special boss spell
    /// animations.
    /// </summary>
    /// <returns></returns>
    public static MapWriteOperation ReplaceBossSpellAnimUpdate()
    {
        return new MapWriteOperation(0x0BF00, new string[]
        {
            "27BDFFE8", // # addiu
			"AFBF0014", // # sw
			"0C015A40", // # jal
			"00002025", // # move
			"0C015A40", // # jal
			"24040001", // # li
			"0C015A40", // # jal
			"24040002", // # li
			"0C015A40", // # jal
			"24040003", // # li
			"0C015A40", // # jal
			"24040004", // # li
			"0C015A40", // # jal
			"24040005", // # li
			"0C015A40", // # jal
			"24040006", // # li
			"8FBF0014", // # lw
			"27BD0018", // # addiu
			"03E00008", // # jr
			"00000000", // # nop
		});
    }
    /// <summary>
    /// {func_name}
    ///
    /// This function queues a given boss spell animation after a boss spell cast, we adjust
    /// this to be called from player also and supply the actor's transform as the source,
    /// not the first enemy transform as usual etc.
    /// </summary>
    /// <returns></returns>
    public static MapWriteOperation ReplaceQueueBossSpellAnim()
    {
        return new MapWriteOperation(0x0BEC8, new string[]
        {
            "3C028008", // # lui
			"2442D0C0", // # addiu
			"00047080", // # sll
			"3C0F8005", // # lui
			"A4400000", // # sh
			"01EE7821", // # addu
			"8DEF4640", // # lw
			"AC440008", // # sw
			"AC45000C", // # sw
			"AC4F0004", // # sw
			"03E00008", // # jr
			"00000000", // # nop
		});
    }
    /// <summary>
    /// {func_name}
    ///
    /// This function finalizes Brian's spell casting input and triggers a combat advance,
    /// we override that to use a custom callback that will trigger boss anims if a related
    /// spell was used.
    /// </summary>
    /// <returns></returns>
    public static MapWriteOperation ReplaceBrianSpellCastInit()
    {
        return new MapWriteOperation(0x07EA8, new string[]
        {
            "27BDFFD0", // # addiu
			"AFB10020", // # sw
			"AFB0001C", // # sw
			"00808025", // # move
			"00A08825", // # move
			"AFBF0024", // # sw
			"AFA60038", // # sw
			"960F011C", // # lhu
			"8E220064", // # lw
			"3C19800C", // # lui
			"000FC040", // # sll
			"0338C821", // # addu
			"97391B26", // # lhu
			"944E0008", // # lhu
			"3C0D800C", // # lui
			"24010002", // # li
			"01D94823", // # subu
			"A4490008", // # sh
			"9603011E", // # lhu
			"44800000", // # mtc1
			"02202025", // # move
			"00035203", // # sra
			"314B000F", // # andi
			"000B6080", // # sll
			"01AC6821", // # addu
			"306F00FF", // # andi
			"8DAD1B14", // # lw
			"000FC100", // # sll
			"030FC021", // # addu
			"0018C080", // # sll
			"01B84021", // # addu
			"950E0018", // # lhu
			"240F000E", // # li
			"240D0012", // # li
			"15C10007", // # bne
			"24060001", // # li
			"96190008", // # lhu
			"24050017", // # li
			"24070016", // # li
			"37290004", // # ori
			"10000004", // # b
			"A6090008", // # sh
			"3C078008", // # lui
			"24050003", // # li
			"8CE7BC2C", // # lw
			"8FAA0038", // # lw
			"00055880", // # sll
			"01655823", // # subu
			"000B5880", // # sll
			"014B6021", // # addu
			"95820002", // # lhu
			"A60F0000", // # sh
			"A60D0120", // # sh
			"A600011C", // # sh
			"A6020004", // # sh
			"96380060", // # lhu
			"E6200018", // # swc1
			"E6200020", // # swc1
			"370E0001", // # ori
			"A62E0060", // # sh
			"24190001", // # li
			"24090001", // # li
			"AFA90014", // # sw
			"AFB90010", // # sw
			"0C00762C", // # jal
			"AFA8002C", // # sw
			"0C016000", // # jal
			"8FA4002C", // # lw
			"8FBF0024", // # lw
			"8FB0001C", // # lw
			"8FB10020", // # lw
			"03E00008", // # jr
			"27BD0030", // # addiu
		});
    }
    /// <summary>
    /// {func_name}
    ///
    /// This function handles the combat state machine for all encounters.  We make a slight
    /// modification here to write the current actor's turn onto special addresses that
    /// can be read by the spell anim state machine, as the game otherwise has no direct way
    /// of determining whose turn it currently is.
    /// </summary>
    /// <returns></returns>
    public static MapWriteOperation ReplaceCombatStateMachine()
    {
        return new MapWriteOperation(0x1DBE8, new string[]
        {
            "27BDFFD8", // # addiu
			"3C068009", // # lui
			"24C6C592", // # addiu
			"AFBF001C", // # sw
			"94C50000", // # lhu
			"3C038009", // # lui
			"2463C594", // # addiu
			"30AE0004", // # andi
			"51C000CF", // # beqzl
			"8FBF001C", // # lw
			"94620000", // # lhu
			"10400003", // # beqz
			"244FFFFF", // # addiu
			"100000C9", // # b
			"A46F0000", // # sh
			"30B80002", // # andi
			"13000010", // # beqz
			"3C198009", // # lui
			"9739C598", // # lhu
			"3C0B8008", // # lui
			"3C0E8008", // # lui
			"00195040", // # sll
			"016A5821", // # addu
			"956BD0B0", // # lhu
			"25CEC998", // # addiu
			"000B60C0", // # sll
			"018B6021", // # addu
			"000C6080", // # sll
			"018B6021", // # addu
			"000C60C0", // # sll
			"258D0024", // # addiu
			"10000003", // # b
			"01AE3821", // # addu
			"3C078008", // # lui
			"24E7BACC", // # addiu
			"94EF0060", // # lhu
			"31F80001", // # andi
			"170000B1", // # bnez
			"3C198008", // # lui
			"8F39C990", // # lw
			"00002025", // # move
			"30AA0400", // # andi
			"13200003", // # beqz
			"34AC0008", // # ori
			"11400022", // # beqz
			"30B90010", // # andi
			"318D0100", // # andi
			"11A00015", // # beqz
			"A4CC0000", // # sh
			"3C048009", // # lui
			"8C84C570", // # lw
			"AFA70024", // # sw
			"2484FFFF", // # addiu
			"308EFFFF", // # andi
			"0C002E83", // # jal
			"01C02025", // # move
			"3C048009", // # lui
			"8C84C570", // # lw
			"0C002EDA", // # jal
			"2484FFFF", // # addiu
			"3C0F8009", // # lui
			"8DEFC568", // # lw
			"3C188009", // # lui
			"8F18C56C", // # lw
			"3C018008", // # lui
			"AC2FD0A8", // # sw
			"3C018008", // # lui
			"8FA70024", // # lw
			"AC38D0AC", // # sw
			"0C00760A", // # jal
			"AFA70024", // # sw
			"3C068009", // # lui
			"3C018008", // # lui
			"AC22BA70", // # sw
			"24C6C592", // # addiu
			"8FA70024", // # lw
			"94C50000", // # lhu
			"1000000F", // # b
			"24040001", // # li
			"13200003", // # beqz
			"30AA0100", // # andi
			"1000000B", // # b
			"24040001", // # li
			"15400009", // # bnez
			"3C0B8008", // # lui
			"956BBAC0", // # lhu
			"34AD0010", // # ori
			"316C0020", // # andi
			"11800004", // # beqz
			"00000000", // # nop
			"A4CD0000", // # sh
			"24040001", // # li
			"31A5FFFF", // # andi
			"10800024", // # beqz
			"30A3FFFB", // # andi
			"30AEFFFE", // # andi
			"A4CE0000", // # sh
			"3C018009", // # lui
			"3C048009", // # lui
			"A420C630", // # sh
			"0C006729", // # jal
			"9484C55C", // # lhu
			"0C0023DB", // # jal
			"00000000", // # nop
			"3C048008", // # lui
			"0C0050F0", // # jal
			"8C846ED8", // # lw
			"3C068009", // # lui
			"24C6C592", // # addiu
			"94C20000", // # lhu
			"3C058008", // # lui
			"2404002B", // # li
			"30580100", // # andi
			"13000003", // # beqz
			"304FFEFF", // # andi
			"A4CF0000", // # sh
			"31E2FFFF", // # andi
			"30590010", // # andi
			"13200007", // # beqz
			"00003025", // # move
			"3C048008", // # lui
			"8C844EE4", // # lw
			"0C009A13", // # jal
			"8CA54EE8", // # lw
			"1000005B", // # b
			"8FBF001C", // # lw
			"0C0099FE", // # jal
			"24050008", // # li
			"10000057", // # b
			"8FBF001C", // # lw
			"A4C30000", // # sh
			"306B0002", // # andi
			"11600009", // # beqz
			"01601825", // # move
			"0C0024CB", // # jal
			"AFA70024", // # sw
			"3C068009", // # lui
			"24C6C592", // # addiu
			"94C30000", // # lhu
			"8FA70024", // # lw
			"306C0002", // # andi
			"01801825", // # move
			"C4E40000", // # lwc1
			"3C088009", // # lui
			"2508C5A4", // # addiu
			"E5040000", // # swc1
			"C4E60008", // # lwc1
			"3C098009", // # lui
			"2529C430", // # addiu
			"10600010", // # beqz
			"E5260000", // # swc1
			"3C0D8009", // # lui
			"95ADC598", // # lhu
			"3C0F8008", // # lui
			"3C018008", // # lui
			"000D7040", // # sll
			"01EE7821", // # addu
			"95EFD0B0", // # lhu
			"000FC0C0", // # sll
			"030FC021", // # addu
			"0018C080", // # sll
			"030FC021", // # addu
			"0018C8C0", // # sll
			"00390821", // # addu
			"10000003", // # b
			"C420C9A8", // # lwc1
			"3C018008", // # lui
			"C420BAC4", // # lwc1
			"10600011", // # beqz
			"3C018009", // # lui
			"3C0A8009", // # lui
			"954AC598", // # lhu
			"3C0C8008", // # lui
			"3C0F8008", // # lui
			"000A5840", // # sll
			"018B6021", // # addu
			"958CD0B0", // # lhu
			"25EFC998", // # addiu
			"000C68C0", // # sll
			"01AC6821", // # addu
			"000D6880", // # sll
			"01AC6821", // # addu
			"000D68C0", // # sll
			"25AE0024", // # addiu
			"10000003", // # b
			"01CF1021", // # addu
			"3C028008", // # lui
			"2442BACC", // # addiu
			"AC27C530", // # sw
			"3C018009", // # lui
			"AC22C534", // # sw
			"8C580064", // # lw
			"8C590068", // # lw
			"C44A0024", // # lwc1
			"C7080018", // # lwc1
			"C7320090", // # lwc1
			"24040002", // # li
			"460A4402", // # mul.s
			"3C018007", // # lui
			"46009102", // # mul.s
			"10600003", // # beqz
			"46102080", // # add.s
			"10000001", // # b
			"24040001", // # li
			"D4281690", // # ldc1
			"460011A1", // # cvt.d.s
			"8C460004", // # lw
			"46283282", // # mul.d
			"8D050000", // # lw
			"8D270000", // # lw
			"462054A0", // # cvt.s.d
			"0C0066A6", // # jal
			"E7B20010", // # swc1
			"3C018009", // # lui
			"A422C55E", // # sh
			"8FBF001C", // # lw
			"27BD0028", // # addiu
			"03E00008", // # jr
			"00000000", // # nop
		});
    }
    /// <summary>
    /// {func_name}
    ///
    /// Custom function that will be dropped near the empty combat state memory to shim
    /// the combat state increment call and additionally run a check for the spell's tag,
    /// which has been dropped into the last + unused 16-bit block at the end of its definition.
    /// </summary>
    /// <returns></returns>
    public static MapWriteOperation CustomHelper_BrianSpellCastCallback()
    {
        return new MapWriteOperation(0x58C00, new string[]
        {
            "27BDFFE8", // # addiu
			"AFBF0014", // # sw
			"AFA40018", // # sw
			"3C058008", // # lui
			"24A5BACC", // # addiu
			"0C00503B", // # jal
			"2404002D", // # li
			"8FA40018", // # lw
			"3C058008", // # lui
			"3C028006", // # lui
			"94830042", // # lhu
			"24A5BACC", // # addiu
			"24428330", // # addiu
			"306E0400", // # andi
			"11C0000C", // # beqz
			"306F00FF", // # andi
			"000FC080", // # sll
			"3C198005", // # lui
			"A4400078", // # sh
			"0338C821", // # addu
			"8F394640", // # lw
			"AC440080", // # sw
			"3C018006", // # lui
			"AC59007C", // # sw
			"AC2583B4", // # sw
			"3C018006", // # lui
			"AC2583B8", // # sw
			"8FBF0014", // # lw
			"27BD0018", // # addiu
			"03E00008", // # jr
			"00000000", // # nop
		});
    }
    /// <summary>
    /// {func_name}
    ///
    /// Custom function to get the spell definition from a given spell code.
    /// </summary>
    /// <returns></returns>
    public static MapWriteOperation CustomHelper_GetSpellDefinition()
    {
        return new MapWriteOperation(0x58CD0, new string[]
        {
            "AFA40000", // # sw
			"308EFFFF", // # andi
			"01C02025", // # move
			"14800003", // # bnez
			"00801825", // # move
			"03E00008", // # jr
			"00001025", // # move
			"00037A03", // # sra
			"31F8000F", // # andi
			"0018C880", // # sll
			"3C08800C", // # lui
			"01194021", // # addu
			"306900FF", // # andi
			"8D081B14", // # lw
			"00095100", // # sll
			"01495021", // # addu
			"000A5080", // # sll
			"010A1021", // # addu
			"03E00008", // # jr
			"00000000", // # nop
		});
    }
    /// <summary>
    /// {func_name}
    ///
    /// Custom function to get the enemy index of a given enemy transform ptr.
    /// </summary>
    /// <returns></returns>
    public static MapWriteOperation CustomHelper_GetEnemyIndex()
    {
        return new MapWriteOperation(0x58DB0, new string[]
        {
            "3C028008", // # lui
			"8C42C990", // # lw
			"3C058008", // # lui
			"00001825", // # move
			"14400003", // # bnez
			"24A5C998", // # addiu
			"03E00008", // # jr
			"2402FFFF", // # li
			"2486FFDC", // # addiu
			"00000000", // # bnel
			"24630001", // # addiu
			"03E00008", // # jr
			"00601025", // # move
			"24630001", // # addiu
			"0062082A", // # slt
			"14208007", // # bnez
			"24A50128", // # addiu
			"2402FFFF", // # li
			"03E00008", // # jr
			"00000000", // # nop
		});
    }
    /// <summary>
    /// {func_name}
    ///
    /// Custom function to update an individual boss spell visual.
    /// </summary>
    /// <returns></returns>
    public static MapWriteOperation CustomHelper_UpdateIndividualBossAnim()
    {
        return new MapWriteOperation(0x57500, new string[]
        {
            "27BDFF98", // # addiu
			"AFBF0034", // # sw
			"AFB10030", // # sw
			"AFB0002C", // # sw
			"00047080", // # sll
			"01C47021", // # addu
			"3C0F8006", // # lui
			"25EF8330", // # addiu
			"000E7080", // # sll
			"01CF8021", // # addu
			"8E080004", // # lw
			"5100006A", // # beqzl
			"8FBF0034", // # lw
			"86180000", // # lh
			"27190001", // # addiu
			"A6190000", // # sh
			"860B0000", // # lh
			"950A0000", // # lhu
			"014B082A", // # slt
			"50200062", // # beqzl
			"8FBF0034", // # lw
			"950C0002", // # lhu
			"3C0E8005", // # lui
			"25CE4690", // # addiu
			"000C6900", // # sll
			"01AE4821", // # addu
			"852F0000", // # lh
			"3C19800C", // # lui
			"27391B90", // # addiu
			"000FC080", // # sll
			"030FC021", // # addu
			"0018C040", // # sll
			"03195021", // # addu
			"AFAA0054", // # sw
			"C5040008", // # lwc1
			"3C118008", // # lui
			"2631D0D0", // # addiu
			"E6240000", // # swc1
			"C5060010", // # lwc1
			"02202825", // # move
			"E6260004", // # swc1
			"8E0B000C", // # lw
			"C56C0010", // # lwc1
			"AFA9005C", // # sw
			"AFA80060", // # sw
			"0C008CBD", // # jal
			"E7AC003C", // # swc1
			"8FA80060", // # lw
			"8FA9005C", // # lw
			"950C0004", // # lhu
			"318D0002", // # andi
			"51A00008", // # beqzl
			"8E03000C", // # lw
			"8E020010", // # lw
			"8E03000C", // # lw
			"C4420000", // # lwc1
			"C44C0004", // # lwc1
			"10000005", // # b
			"C44E0008", // # lwc1
			"8E03000C", // # lw
			"C4620000", // # lwc1
			"C46C0004", // # lwc1
			"C46E0008", // # lwc1
			"C4600024", // # lwc1
			"C6280000", // # lwc1
			"C510000C", // # lwc1
			"C6240004", // # lwc1
			"46004282", // # mul.s
			"C5280008", // # lwc1
			"3C018008", // # lui
			"46008482", // # mul.s
			"E428D0D0", // # swc1
			"3C018008", // # lui
			"46002182", // # mul.s
			"460A1080", // # add.s
			"C52A000C", // # lwc1
			"46126300", // # add.s
			"E42AD0D4", // # swc1
			"8E020008", // # lw
			"46067380", // # add.s
			"3C018008", // # lui
			"50400024", // # beqzl
			"8FBF0034", // # lw
			"C450001C", // # lwc1
			"C7B2003C", // # lwc1
			"8FAE0054", // # lw
			"E430D0D8", // # swc1
			"95250004", // # lhu
			"95240002", // # lhu
			"AFB1001C", // # sw
			"E7AE0010", // # swc1
			"E7B20014", // # swc1
			"AFAE0018", // # sw
			"8E0F000C", // # lw
			"44061000", // # mfc1
			"44076000", // # mfc1
			"AFA80060", // # sw
			"0C005DFE", // # jal
			"AFAF0020", // # sw
			"8FA80060", // # lw
			"24040001", // # li
			"95020004", // # lhu
			"30580004", // # andi
			"53000006", // # beqzl
			"30590001", // # andi
			"0C004FC8", // # jal
			"AFA80060", // # sw
			"8FA80060", // # lw
			"95020004", // # lhu
			"30590001", // # andi
			"53200004", // # beqzl
			"8E0A0004", // # lw
			"10000004", // # b
			"AE000004", // # sw
			"8E0A0004", // # lw
			"254B0018", // # addiu
			"AE0B0004", // # sw
			"8FBF0034", // # lw
			"8FB0002C", // # lw
			"8FB10030", // # lw
			"03E00008", // # jr
			"27BD0068", // # addiu
		});
    }
    /// <summary>
    /// {func_name}
    ///
    /// Custom function to queue a boss spell animation.
    /// </summary>
    /// <returns></returns>
    public static MapWriteOperation CustomHelper_EnemySpellCallback()
    {
        return new MapWriteOperation(0x58E80, new string[]
        {
            "27BDFFD8", // # addiu
			"AFBF0014", // # sw
			"AFA40028", // # sw
			"AFA5002C", // # sw
			"0C01606C", // # jal
			"8FA4002C", // # lw
			"00000000", // # bltz
			"97A4002A", // # lhu
			"0C016034", // # jal
			"AFA20018", // # sw
			"10400017", // # beqz
			"8FA50018", // # lw
			"94440042", // # lhu
			"00057880", // # sll
			"01E57821", // # addu
			"308E0400", // # andi
			"11C00011", // # beqz
			"000F7880", // # sll
			"3C188006", // # lui
			"27188330", // # addiu
			"309900FF", // # andi
			"01F81821", // # addu
			"00194080", // # sll
			"3C098005", // # lui
			"A4600000", // # sh
			"01284821", // # addu
			"8D294640", // # lw
			"8FAA002C", // # lw
			"3C0B8008", // # lui
			"256BBACC", // # addiu
			"AC620008", // # sw
			"AC6B0010", // # sw
			"AC690004", // # sw
			"AC6A000C", // # sw
			"8FBF0014", // # lw
			"27BD0028", // # addiu
			"03E00008", // # jr
			"00000000", // # nop
		});
    }
}
