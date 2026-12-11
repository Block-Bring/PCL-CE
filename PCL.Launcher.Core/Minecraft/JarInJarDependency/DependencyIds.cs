namespace PCL;

/// <summary>内嵌模组（Jar-in-Jar）依赖状态。</summary>
public enum JijDepStatus
{
    Installed,
    Disabled,
    Bundled,
    VersionMismatch,
    Missing
}