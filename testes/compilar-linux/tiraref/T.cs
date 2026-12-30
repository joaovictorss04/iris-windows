using System; using System.Linq; using Mono.Cecil; using Mono.Cecil.Cil;
// Deixa as bibliotecas de referência do WPF "vivas" o bastante para o mono: tira a marca de referência, todo método vazio devolve o valor padrão,
// e os campos estáticos (ControlType.Button…) viram objetos vazios, um diferente do outro. Só para provas de entendimento fora do Windows.
foreach (var f in args) {
  var a = AssemblyDefinition.ReadAssembly(f, new ReaderParameters { InMemory = true }); var m = a.MainModule;
  foreach (var c in a.CustomAttributes.Where(x => x.AttributeType.Name == "ReferenceAssemblyAttribute").ToList()) a.CustomAttributes.Remove(c); m.Attributes &= ~ModuleAttributes.StrongNameSigned;
  var core = m.TypeSystem.CoreLibrary; var tipo = new TypeReference("System", "Type", m, core); var hnd = new TypeReference("System", "RuntimeTypeHandle", m, core, true); var fs = new TypeReference("System.Runtime.Serialization", "FormatterServices", m, core);
  var pega = new MethodReference("GetTypeFromHandle", tipo, tipo); pega.Parameters.Add(new ParameterDefinition(hnd)); var novo = new MethodReference("GetUninitializedObject", m.TypeSystem.Object, fs); novo.Parameters.Add(new ParameterDefinition(tipo));
  foreach (var t in m.GetTypes()) foreach (var x in t.Methods) {
    if (x.IsAbstract || x.IsPInvokeImpl || x.IsRuntime || x.IsInternalCall) continue; if (x.HasBody && x.Body.Instructions.Count > 0) continue;
    x.Body = new MethodBody(x); var il = x.Body.GetILProcessor(); x.Body.InitLocals = true;
    if (x.Name == ".cctor") foreach (var c in t.Fields.Where(c => c.IsStatic && !c.IsLiteral && !c.FieldType.IsValueType && !c.FieldType.IsArray && c.FieldType.FullName != "System.String" && !t.HasGenericParameters)) { var d = c.FieldType as TypeDefinition; if (d == null || d.IsAbstract || d.IsInterface) continue; il.Emit(OpCodes.Ldtoken, c.FieldType); il.Emit(OpCodes.Call, pega); il.Emit(OpCodes.Call, novo); il.Emit(OpCodes.Castclass, c.FieldType); il.Emit(OpCodes.Stsfld, c); }
    if (t.Name == "AutomationIdentifier" && x.Name == "get_Id") { var rh = new MethodReference("GetHashCode", m.TypeSystem.Int32, new TypeReference("System.Runtime.CompilerServices", "RuntimeHelpers", m, core)); rh.Parameters.Add(new ParameterDefinition(m.TypeSystem.Object)); il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Call, rh); }
    else if (t.Name == "BrushConverter" && x.Name == "ConvertFrom") { var b = m.GetType("System.Windows.Media.SolidColorBrush"); il.Emit(OpCodes.Ldtoken, b); il.Emit(OpCodes.Call, pega); il.Emit(OpCodes.Call, novo); }
    else if (t.Name == "ColorConverter" && x.Name.StartsWith("ConvertFrom") && x.ReturnType.MetadataType == MetadataType.Object) { var cor = m.GetType("System.Windows.Media.Color"); var v0 = new VariableDefinition(cor); x.Body.Variables.Add(v0); il.Emit(OpCodes.Ldloc, v0); il.Emit(OpCodes.Box, cor); }
    else if (x.ReturnType is TypeDefinition && !((TypeDefinition)x.ReturnType).IsValueType && !((TypeDefinition)x.ReturnType).IsAbstract && !((TypeDefinition)x.ReturnType).IsInterface && !((TypeDefinition)x.ReturnType).HasGenericParameters) { il.Emit(OpCodes.Ldtoken, x.ReturnType); il.Emit(OpCodes.Call, pega); il.Emit(OpCodes.Call, novo); il.Emit(OpCodes.Castclass, x.ReturnType); }
    else if (x.ReturnType.MetadataType != MetadataType.Void) { var v = new VariableDefinition(x.ReturnType is ByReferenceType ? m.TypeSystem.IntPtr : x.ReturnType); x.Body.Variables.Add(v); il.Emit(OpCodes.Ldloc, v); }
    il.Emit(OpCodes.Ret);
  }
  a.Write(f);
}

if (Environment.GetEnvironmentVariable("NATIVAS") != null) { var ir = AssemblyDefinition.ReadAssembly(Environment.GetEnvironmentVariable("NATIVAS")); var n = ir.MainModule.GetTypes().SelectMany(t => t.Methods).Where(x => x.IsPInvokeImpl).Select(x => new { d = x.PInvokeInfo.Module.Name.ToLowerInvariant(), e = x.PInvokeInfo.EntryPoint }).Distinct().ToList();
  System.IO.File.WriteAllText("nativas.c", string.Join("\n", n.Select(x => x.e).Where(x => !x.StartsWith("#")).SelectMany(x => new[] { x, x + "W" }).Distinct().Select(x => "long " + x + "(){return 0;}")));
  System.IO.File.WriteAllText("Iris.exe.config", "<configuration>" + string.Join("", n.Select(x => x.d).Distinct().Select(d => "<dllmap dll=\"" + d + "\" target=\"" + System.IO.Path.GetFullPath("libnativas.so") + "\"/>")) + "</configuration>"); }
