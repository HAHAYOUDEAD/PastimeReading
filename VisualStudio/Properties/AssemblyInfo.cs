using MelonLoader;
using System.Reflection;
using System.Runtime.InteropServices;
using PastimeReading;

//This is a C# comment. Comments have no impact on compilation.

//ModName, ModVersion, ModAuthor, and ModNamespace.ModClassInheritingFromMelonMod all need changed.

[assembly: AssemblyTitle("PastimeReading")]
[assembly: AssemblyCopyright("Created by Waltz")]



//Version numbers in C# are a set of 1 to 4 positive integers separated by periods.
//Mods typically use 3 numbers. For example: 1.2.1
//The mod version need specified in three places.
[assembly: AssemblyVersion("2.0.0")]
[assembly: AssemblyFileVersion("2.0.0")]
[assembly: MelonInfo(typeof(ReadMain), "PastimeReading", "2.0.0", "Waltz", null)]
[assembly: MelonOptionalDependencies(Utility.audioManagerAssemblyName, Utility.unityExplorerAssemblyName)]


//This tells MelonLoader that the mod is only for The Long Dark.
[assembly: MelonGame("Hinterland", "TheLongDark")]