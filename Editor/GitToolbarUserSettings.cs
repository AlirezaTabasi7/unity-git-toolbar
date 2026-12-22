using UnityEditor;
using UnityEngine;

namespace GitToolbar
{
    /// <summary>
    /// What a left-click on the toolbar status does.
    /// </summary>
    public enum LeftClickAction
    {
        [InspectorName("Show Log")] ShowLog = 0,
        /// <summary>Resolve conflicts, commit, publish, pull or push, whichever the current state needs; otherwise Show Log.</summary>
        Smart = 1,
        Commit = 2,
        Fetch = 3,
        Pull = 4,
        Push = 5,
    }

    /// <summary>
    /// Personal settings for the git toolbar. Saved in UserSettings, so they're not shared with the team.
    /// Shown in Project Settings > Git Toolbar, under Personal.
    /// </summary>
    [FilePath("UserSettings/GitToolbarUserSettings.asset", FilePathAttribute.Location.ProjectFolder)]
    public class GitToolbarUserSettings : ScriptableSingleton<GitToolbarUserSettings>
    {
        [Tooltip("What a left-click on the toolbar status does. Smart picks what the current state needs: Resolve Conflicts, Commit, Publish, Pull or Push. If the action can't run right now, it shows the log instead.")]
        public LeftClickAction LeftClick = LeftClickAction.ShowLog;

        public void Save() => Save(true);
    }
}
