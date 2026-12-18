using System.Windows;
using System.Windows.Input;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Window part that holds the optional title bar commands: help, instruction, video and settings.
    /// </summary>
    public partial class CrystalWindow
    {
        private static DependencyProperty RegisterCommand(string name)
            => DependencyProperty.Register(name, typeof(ICommand), typeof(CrystalWindow), new PropertyMetadata(null));

        /// <summary>Identifies the <c>HelpCommand</c> dependency property.</summary>
        public static readonly DependencyProperty HelpCommandProperty = RegisterCommand(nameof(HelpCommand));
        /// <summary>Identifies the <c>InstructionCommand</c> dependency property.</summary>
        public static readonly DependencyProperty InstructionCommandProperty = RegisterCommand(nameof(InstructionCommand));
        /// <summary>Identifies the <c>VideoCommand</c> dependency property.</summary>
        public static readonly DependencyProperty VideoCommandProperty = RegisterCommand(nameof(VideoCommand));
        /// <summary>Identifies the <c>SettingsCommand</c> dependency property.</summary>
        public static readonly DependencyProperty SettingsCommandProperty = RegisterCommand(nameof(SettingsCommand));

        /// <summary>Gets or sets the command for the help action of the window.</summary>
        public ICommand? HelpCommand { get => (ICommand?)GetValue(HelpCommandProperty); set => SetValue(HelpCommandProperty, value); }
        /// <summary>Gets or sets the command for the instruction action of the window.</summary>
        public ICommand? InstructionCommand { get => (ICommand?)GetValue(InstructionCommandProperty); set => SetValue(InstructionCommandProperty, value); }
        /// <summary>Gets or sets the command for the video action of the window.</summary>
        public ICommand? VideoCommand { get => (ICommand?)GetValue(VideoCommandProperty); set => SetValue(VideoCommandProperty, value); }
        /// <summary>Gets or sets the command for the settings action of the window.</summary>
        public ICommand? SettingsCommand { get => (ICommand?)GetValue(SettingsCommandProperty); set => SetValue(SettingsCommandProperty, value); }
    }
}