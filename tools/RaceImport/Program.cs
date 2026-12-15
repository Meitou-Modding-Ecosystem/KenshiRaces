using RaceImport;

// Fits a Biped .glb body onto one of the game's human skeletons (docs/race-import.md). Arguments: the model, the game folder (its
// skeleton, human body and part map are read), the output folder, the files' stem (e.g. kenshiraces_leomamale), then optionally the rig
// (male or female, default male), the slimming strength (0 to 1, default 1), bust=male|female, neck=<share>, headpitch=<degrees> and the flags and parts of
// docs/race-import.md "Run it". "tail" bakes a rigged tail's wag poses and "tailfit" places one on a fitted body (docs/race-import.md "Tails");
// "human" writes the game's own human body with parts merged into it (docs/race-import.md "Human body").
try
{
    return args.FirstOrDefault() switch
    {
        "tail" => Tail(args[1..]),
        "tailfit" => TailPlace(args[1..]),
        "human" => Human(args[1..]),
        _ => Body(args),
    };
}
catch (Exception e) when (e is InvalidDataException or IOException or KeyNotFoundException)
{
    Console.Error.WriteLine($"Race import failed: {e.Message}");
    return 1;
}

// A body: the fit.
static int Body(string[] args)
{
    if (args.Length < 4 || ImportOptions.Parse(args.Skip(4)) is not { } options)
    {
        Console.Error.WriteLine("Usage: RaceImport <model.glb> <Kenshi folder> <output folder> <stem> [male|female] [slim 0-1] [bust=male|female] [neck=<share>] [headpitch=<degrees>] [wings] [headless] [ears] [nohair] [hairback] [skintone] [palms] [rigid] [conform] [platetone] [redtone] [hips] [tailtrim] [pulltail] [bulky] [hair] [colour=<high.glb>] [attach=<part.glb>[@<spec>]]...");
        Console.Error.WriteLine("       RaceImport tail <tail.glb> <output folder> <stem> [length=<units>] [steps=<n>] [bend=<degrees>]");
        Console.Error.WriteLine("       RaceImport human <Kenshi folder> <output folder> <stem> [male|female] [earless] [attach=<part.glb>[@<spec>]]...");
        Console.Error.WriteLine("       RaceImport tailfit <body.mesh> <Kenshi folder> male|female [lift=<units>] [inset=<units>]");
        return 2;
    }

    Console.WriteLine(BodyImporter.Import(args[0], args[1], args[2], args[3], options));
    return 0;
}

// A tail's wag poses.
static int Tail(string[] args)
{
    if (args.Length < 3 || TailOptions.Parse(args.Skip(3)) is not { } options) return Body([]);

    Console.WriteLine(TailBake.Bake(args[0], args[1], args[2], options));
    return 0;
}

// A tail's place on a fitted body.
static int TailPlace(string[] args)
{
    if (args.Length < 3 || HumanRig.Named(args[2]) is not { } rig || TailFitOptions.Parse(args.Skip(3)) is not { } options) return Body([]);

    Console.WriteLine(TailFit.Fit(args[0], args[1], rig, options));
    return 0;
}

// The game's human body with parts.
static int Human(string[] args)
{
    if (args.Length < 3 || ImportOptions.Parse(args.Skip(3)) is not { } options) return Body([]);

    Console.WriteLine(HumanImport.Import(args[0], args[1], args[2], options));
    return 0;
}
