using System.Reflection;

[assembly: AssemblyTitle(modName)]
[assembly: AssemblyCopyright("Created by " + modAuthor)]

[assembly: AssemblyVersion(modVersion)]
[assembly: AssemblyFileVersion(modVersion)]
[assembly: MelonInfo(typeof(PastimeReading.ReadMain), modName, modVersion, modAuthor)]
[assembly: MelonOptionalDependencies(audioManagerAssemblyName)]

[assembly: MelonGame("Hinterland", "TheLongDark")]
