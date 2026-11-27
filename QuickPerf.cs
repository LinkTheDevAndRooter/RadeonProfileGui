using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace RadeonPowerProfileManagerCsc
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    internal sealed class MainForm : Form
    {
        private const string BalancedGuid = "381b4222-f694-41f0-9685-ff5bb260df2e";
        private const string HighPerformanceGuid = "8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c";
        private const string GraphicsPreferencesKey = @"Software\Microsoft\DirectX\UserGpuPreferences";

        private readonly Label _activePlanLabel;
        private readonly TextBox _exePathTextBox;
        private readonly ComboBox _gpuModeComboBox;
        private readonly TextBox _logTextBox;

        public MainForm()
        {
            Text = "Gestor de Perfiles de Energía y AMD Radeon";
            Size = new Size(640, 440);
            MinimumSize = new Size(580, 380);
            StartPosition = FormStartPosition.CenterScreen;

            _activePlanLabel = new Label
            {
                Text = "Plan de energía actual: Cargando...",
                Location = new Point(16, 16),
                Size = new Size(520, 24),
                Font = new Font(Font.FontFamily, 10F, FontStyle.Bold)
            };

            Button refreshPlanButton = new Button
            {
                Text = "Actualizar",
                Location = new Point(542, 14),
                Size = new Size(70, 28)
            };
            refreshPlanButton.Click += delegate { RefreshActivePlan(); };

            Label exeLabel = new Label
            {
                Text = "Aplicación / Juego (.exe):",
                Location = new Point(16, 54),
                Size = new Size(200, 20)
            };

            _exePathTextBox = new TextBox
            {
                Location = new Point(16, 76),
                Size = new Size(495, 26)
            };

            Button browseButton = new Button
            {
                Text = "Examinar...",
                Location = new Point(519, 75),
                Size = new Size(93, 28)
            };
            browseButton.Click += delegate { BrowseExecutable(); };

            Label gpuLabel = new Label
            {
                Text = "Preferencia de GPU en Windows para esa app:",
                Location = new Point(16, 114),
                Size = new Size(270, 20)
            };

            _gpuModeComboBox = new ComboBox
            {
                Location = new Point(16, 136),
                Size = new Size(260, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _gpuModeComboBox.Items.Add("Alto rendimiento (GpuPreference=2)");
            _gpuModeComboBox.Items.Add("Ahorro de energía (GpuPreference=1)");
            _gpuModeComboBox.Items.Add("Predeterminado del sistema (Restablecer)");
            _gpuModeComboBox.SelectedIndex = 0;

            Button performanceButton = new Button
            {
                Text = "Perfil Rendimiento",
                Location = new Point(16, 180),
                Size = new Size(165, 36)
            };
            performanceButton.Click += delegate { ApplyPerformanceProfile(); };

            Button balancedButton = new Button
            {
                Text = "Perfil Equilibrado",
                Location = new Point(191, 180),
                Size = new Size(165, 36)
            };
            balancedButton.Click += delegate { ApplyBalancedProfile(); };

            Button openAdrenalinButton = new Button
            {
                Text = "Abrir AMD Software",
                Location = new Point(366, 180),
                Size = new Size(145, 36)
            };
            openAdrenalinButton.Click += delegate { LaunchRadeonSoftware(); };

            Button listPlansButton = new Button
            {
                Text = "Ver Planes",
                Location = new Point(519, 180),
                Size = new Size(93, 36)
            };
            listPlansButton.Click += delegate { ShowPowerSchemes(); };

            Label logLabel = new Label
            {
                Text = "Registro de acciones:",
                Location = new Point(16, 228),
                Size = new Size(200, 20)
            };

            _logTextBox = new TextBox
            {
                Location = new Point(16, 250),
                Size = new Size(596, 135),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            Controls.Add(_activePlanLabel);
            Controls.Add(refreshPlanButton);
            Controls.Add(exeLabel);
            Controls.Add(_exePathTextBox);
            Controls.Add(browseButton);
            Controls.Add(gpuLabel);
            Controls.Add(_gpuModeComboBox);
            Controls.Add(performanceButton);
            Controls.Add(balancedButton);
            Controls.Add(openAdrenalinButton);
            Controls.Add(listPlansButton);
            Controls.Add(logLabel);
            Controls.Add(_logTextBox);

            RefreshActivePlan();
        }

        private void BrowseExecutable()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Seleccionar ejecutable";
                dialog.Filter = "Archivos ejecutables (*.exe)|*.exe|Todos los archivos (*.*)|*.*";
                dialog.CheckFileExists = true;

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _exePathTextBox.Text = dialog.FileName;
                    AppendLog("Seleccionado: " + dialog.FileName);
                }
            }
        }

        private void ApplyPerformanceProfile()
        {
            AppendLog("Aplicando perfil de rendimiento...");
            SetPowerPlan(HighPerformanceGuid, "Alto rendimiento");

            string exePath = _exePathTextBox.Text.Trim().Trim('"');
            if (!string.IsNullOrWhiteSpace(exePath))
            {
                int gpuValue = 2;
                if (_gpuModeComboBox.SelectedIndex == 1)
                {
                    gpuValue = 1;
                }
                else if (_gpuModeComboBox.SelectedIndex == 2)
                {
                    gpuValue = 0;
                }

                SetAppGpuPreference(exePath, gpuValue);
            }

            RefreshActivePlan();
        }

        private void ApplyBalancedProfile()
        {
            AppendLog("Aplicando perfil equilibrado...");
            SetPowerPlan(BalancedGuid, "Equilibrado");

            string exePath = _exePathTextBox.Text.Trim().Trim('"');
            if (!string.IsNullOrWhiteSpace(exePath))
            {
                SetAppGpuPreference(exePath, 0);
            }

            RefreshActivePlan();
        }

        private void SetPowerPlan(string guid, string label)
        {
            string stdOut;
            string stdErr;
            int exitCode = RunProcess("powercfg", "/setactive " + guid, out stdOut, out stdErr);

            if (exitCode == 0)
            {
                AppendLog("[OK] Plan de energía cambiado a: " + label);
            }
            else
            {
                AppendLog("[AVISO] No se pudo activar '" + label + "' (" + guid + "). Revisa si el plan existe en este equipo.");
                if (!string.IsNullOrWhiteSpace(stdErr))
                {
                    AppendLog(stdErr.Trim());
                }
            }
        }

        private void RefreshActivePlan()
        {
            string activePlan = GetActivePowerPlanName();
            _activePlanLabel.Text = "Plan de energía actual: " + activePlan;
        }

        private static string GetActivePowerPlanName()
        {
            string stdOut;
            string stdErr;
            int exitCode = RunProcess("powercfg", "/getactivescheme", out stdOut, out stdErr);

            if (exitCode != 0 || string.IsNullOrWhiteSpace(stdOut))
            {
                return "No disponible";
            }

            string output = stdOut.Trim();
            int openParen = output.LastIndexOf('(');
            int closeParen = output.LastIndexOf(')');
            if (openParen >= 0 && closeParen > openParen)
            {
                return output.Substring(openParen + 1, closeParen - openParen - 1).Trim();
            }

            return output;
        }

        private void ShowPowerSchemes()
        {
            string stdOut;
            string stdErr;
            RunProcess("powercfg", "/list", out stdOut, out stdErr);

            string output = string.IsNullOrWhiteSpace(stdOut) ? stdErr : stdOut;
            AppendLog("--- Planes de energía disponibles ---");
            AppendLog(output.Trim());
        }

        private void SetAppGpuPreference(string exePath, int gpuPreference)
        {
            string normalizedPath;
            try
            {
                normalizedPath = Path.GetFullPath(exePath);
            }
            catch (Exception ex)
            {
                AppendLog("[ERROR] Ruta no válida: " + ex.Message);
                return;
            }

            if (!File.Exists(normalizedPath))
            {
                AppendLog("[AVISO] No se encontró el archivo: " + normalizedPath);
                return;
            }

            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(GraphicsPreferencesKey, true))
                {
                    if (gpuPreference == 0)
                    {
                        key.DeleteValue(normalizedPath, false);
                        AppendLog("[OK] Preferencia GPU restablecida para: " + Path.GetFileName(normalizedPath));
                    }
                    else
                    {
                        key.SetValue(normalizedPath, "GpuPreference=" + gpuPreference + ";", RegistryValueKind.String);
                        string modeLabel = gpuPreference == 2 ? "Alto rendimiento" : "Ahorro de energía";
                        AppendLog("[OK] Preferencia GPU (" + modeLabel + ") asignada a: " + Path.GetFileName(normalizedPath));
                    }
                }
            }
            catch (Exception ex)
            {
                AppendLog("[ERROR] No se pudo escribir en el registro: " + ex.Message);
            }
        }

        private void LaunchRadeonSoftware()
        {
            string[] candidatePaths = new string[]
            {
                @"C:\Program Files\AMD\CNext\CNext\RadeonSoftware.exe",
                @"C:\Program Files\AMD\CNext\CNext\AMDRSServ.exe"
            };

            for (int i = 0; i < candidatePaths.Length; i++)
            {
                string path = candidatePaths[i];
                if (File.Exists(path))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = path,
                        UseShellExecute = true
                    });
                    AppendLog("[OK] Iniciando: " + path);
                    return;
                }
            }

            AppendLog("[AVISO] No se encontró RadeonSoftware.exe en las rutas estándar.");
        }

        private void AppendLog(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            _logTextBox.AppendText("[" + timestamp + "] " + message + Environment.NewLine);
        }

        private static int RunProcess(string fileName, string arguments, out string stdOut, out string stdErr)
        {
            using (Process process = new Process())
            {
                process.StartInfo = new ProcessStartInfo
                {
                    FileName = fileName,
                    Arguments = arguments,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                process.Start();
                stdOut = process.StandardOutput.ReadToEnd();
                stdErr = process.StandardError.ReadToEnd();
                process.WaitForExit();
                return process.ExitCode;
            }
        }
    }
}