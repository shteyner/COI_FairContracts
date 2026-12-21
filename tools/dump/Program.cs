using ICSharpCode.Decompiler;
using ICSharpCode.Decompiler.CSharp;
using ICSharpCode.Decompiler.Metadata;

// Usage: dump <dll> <out.cs>
// Decompiles a whole game library into one file, so that it can be searched for usages.
// The output is game code: keep it in work/ (ignored by git) and never commit it.
var dll = args[0];
var settings = new DecompilerSettings(LanguageVersion.CSharp10_0) { ThrowOnAssemblyResolveErrors = false };
var resolver = new UniversalAssemblyResolver(dll, false, null);
resolver.AddSearchDirectory(Path.GetDirectoryName(dll));
var decompiler = new CSharpDecompiler(dll, resolver, settings);
Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(args[1])));
File.WriteAllText(args[1], decompiler.DecompileWholeModuleAsString());
