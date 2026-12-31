using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using Tekla.Structures;
using Tekla.Structures.Drawing;
using Tekla.Structures.Model;
using Tekla.Structures.Model.Operations;

namespace TeklaToolkit
{
    /// <summary>
    /// 通用 Tekla Structures 自动编号与批量创建构件图/零件图工具 (兼容 Tekla 19.1 / 2024)
    /// 编译命令 (.NET Framework 4.x):
    /// C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:exe /out:TeklaAutoNumberAndDraw.exe ^
    ///   /r:"<TeklaBin>\Tekla.Structures.dll" /r:"<TeklaBin>\Tekla.Structures.Model.dll" /r:"<TeklaBin>\Tekla.Structures.Drawing.dll" ^
    ///   TeklaAutoNumberAndDraw.cs
    /// </summary>
    internal class Program
    {
        private static readonly string[] CandidatePluginDirs = new[]
        {
            Environment.GetEnvironmentVariable("TEKLA_BIN_DIR") ?? "",
            @"C:\TeklaStructures\2024.0\bin",
            @"C:\Program Files\Tekla Structures\19.1\nt\bin\plugins",
            @"C:\Program Files\Tekla Structures\19.1\nt\bin\plugins"
        };

        [STAThread]
        private static int Main(string[] args)
        {
            string resolvedDir = ResolveTeklaDir();
            AppDomain.CurrentDomain.AssemblyResolve += (sender, eventArgs) =>
            {
                string simpleName = new AssemblyName(eventArgs.Name).Name;
                if (!string.IsNullOrEmpty(resolvedDir))
                {
                    string candidate = Path.Combine(resolvedDir, simpleName + ".dll");
                    if (File.Exists(candidate))
                        return System.Reflection.Assembly.LoadFrom(candidate);
                }
                return null;
            };

            return Run();
        }

        private static string ResolveTeklaDir()
        {
            foreach (string d in CandidatePluginDirs)
            {
                if (!string.IsNullOrEmpty(d) && File.Exists(Path.Combine(d, "Tekla.Structures.Model.dll")))
                    return d;
            }
            return "";
        }

        private static int Run()
        {
            Model model = new Model();
            if (!model.GetConnectionStatus())
            {
                Console.WriteLine("[错误] 未能连接到运行中的 Tekla Structures，请先打开目标模型。");
                return 1;
            }

            var parts = new ArrayList();
            ModelObjectEnumerator moe = model.GetModelObjectSelector().GetAllObjects();
            while (moe.MoveNext())
            {
                if (moe.Current is Tekla.Structures.Model.Part)
                    parts.Add(moe.Current);
            }

            if (parts.Count == 0)
            {
                Console.WriteLine("当前模型中没有零件可编号出图。");
                return 1;
            }

            var uiSelector = new Tekla.Structures.Model.UI.ModelObjectSelector();
            uiSelector.Select(parts);
            Console.WriteLine("已选中模型全部零件: " + parts.Count + " 个");

            string macroDirsRaw = "";
            TeklaStructuresSettings.GetAdvancedOption("XS_MACRO_DIRECTORY", ref macroDirsRaw);
            string targetMacroDir = null;
            if (!string.IsNullOrEmpty(macroDirsRaw))
            {
                foreach (string d in macroDirsRaw.Split(';'))
                {
                    string trimmed = d.Trim();
                    if (!string.IsNullOrEmpty(trimmed) && Directory.Exists(trimmed))
                    {
                        targetMacroDir = trimmed;
                        break;
                    }
                }
            }
            if (string.IsNullOrEmpty(targetMacroDir))
                targetMacroDir = @"C:\Program Files\Tekla Structures\19.1\environments\china\macros";

            string modelingMacroDir = Path.Combine(targetMacroDir, "modeling");
            Directory.CreateDirectory(modelingMacroDir);

            string macroName = "AutoNumberAndDraw.cs";
            string macroPath = Path.Combine(modelingMacroDir, macroName);
            string macroCode = @"namespace Tekla.Technology.Akit.UserScript
{
    public class Script
    {
        public static void Run(Tekla.Technology.Akit.IScript akit)
        {
            akit.Callback(""acmd_partnumbers_all"", """", ""main_frame"");
            akit.Callback(""acmd_create_dim_assembly_drawings"", """", ""main_frame"");
            akit.Callback(""acmd_create_dim_part_drawings"", """", ""main_frame"");
        }
    }
}
";
            File.WriteAllText(macroPath, macroCode, System.Text.Encoding.Default);
            bool started = Operation.RunMacro(macroName);
            Console.WriteLine("已触发自动编号与出图宏: " + started);

            int waitedMs = 0;
            while (Operation.IsMacroRunning() && waitedMs < 120000)
            {
                Thread.Sleep(500);
                waitedMs += 500;
            }
            Thread.Sleep(1000);

            var dh = new DrawingHandler();
            DrawingEnumerator de = dh.GetDrawings();
            int asmCount = 0, partCount = 0, gaCount = 0;
            while (de.MoveNext())
            {
                if (de.Current is AssemblyDrawing) asmCount++;
                else if (de.Current is SinglePartDrawing) partCount++;
                else if (de.Current is GADrawing) gaCount++;
            }

            Console.WriteLine(string.Format(
                "出图完成 => 构件加工图: {0} 张 | 零件下料图: {1} 张 | 布置图: {2} 张",
                asmCount, partCount, gaCount));
            return 0;
        }
    }
}
