// VersionCheck.cs
// Copyright Karel Kroeze, 2020-2020

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using UnityEngine;
using Verse;
using Version = System.Version;

namespace ModManager;

public class VersionCheck : Dependency
{
    private static readonly int TICKS_PER_FRAME = 10;
    private static readonly HttpClient httpClient = new();
    private bool completed;
    private bool downloading;
    private Exception exception;
    private int frame;
    private Manifest onlineManifest;

    public VersionCheck(Manifest parent) : base(parent, parent.Mod.PackageId)
    {
        // start crunching those downloads
        _ = FetchManifest(parent.manifestUri);
    }

    public override int Severity
    {
        get
        {
            if (Prefs.DevMode && exception != null)
            {
                return 3;
            }

            if (exception != null)
            {
                return 0;
            }

            if (downloading)
            {
                return 1;
            }

            return IsSatisfied ? 0 : 2;
        }
    }

    public override bool IsApplicable => parent.Mod.Active &&
                                         (ModManager.Settings.ShowVersionChecksOnSteamMods ||
                                          parent.Mod.Source == ContentSource.ModsFolder);

    public override List<FloatMenuOption> Resolvers
    {
        get
        {
            var options = Utilities.NewOptionsList;
            if (onlineManifest != null && !onlineManifest.downloadUri.NullOrEmpty())
            {
                options.Add(new FloatMenuOption(I18n.OpenDownloadUri(onlineManifest.downloadUri),
                    () => SteamUtility.OpenUrl(onlineManifest.downloadUri)));
            }
            else
            {
                options.Add(new FloatMenuOption(I18n.NoDownloadUri, null));
            }

            return options;
        }
    }

    public override string Tooltip
    {
        get
        {
            if (exception != null)
            {
                return I18n.FetchingOnlineManifestFailed(exception.Message);
            }

            if (downloading)
            {
                return I18n.DownloadPending;
            }

            return IsSatisfied
                ? I18n.LatestVersion
                : I18n.NewVersionAvailable(parent.Version, onlineManifest.Version ?? new Version());
        }
    }

    public override Color Color
    {
        get
        {
            if (exception != null)
            {
                return Color.yellow;
            }

            if (downloading)
            {
                return Color.white;
            }

            return IsSatisfied ? Color.green : GenUI.MouseoverColor;
        }
    }

    public override Texture2D StatusIcon
    {
        get
        {
            if (exception != null)
            {
                return Resources.Warning;
            }

            if (!downloading)
            {
                return IsSatisfied ? Resources.Check : Resources.Status_Up;
            }

            var index = frame++ % TICKS_PER_FRAME;
            return Resources.Spinner[index % Resources.Spinner.Length];
        }
    }

    public override bool IsSatisfied =>
        completed && !downloading && exception == null && onlineManifest.Version <= parent.Version;

    public override string RequirementTypeLabel => "VersionCheck".Translate();

    private async Task FetchManifest(string manifestUri)
    {
        downloading = true;
        try
        {
            var raw = await httpClient.GetStringAsync(manifestUri);
            onlineManifest = DirectXmlLoader.ItemFromXmlString<Manifest>(raw, manifestUri);
        }
        catch (HttpRequestException ex)
        {
            exception = ex;
            if (Prefs.DevMode)
            {
                Log.Warning($"Failed to fetch {manifestUri} ({ex.StatusCode}:\n{ex.Message}");
            }
        }
        catch (Exception ex)
        {
            exception = ex;
            Log.Error($"Exception fetching {manifestUri}:\n{ex}");
        }
        finally
        {
            downloading = false;
            completed = true;
        }
    }

    protected override bool CheckSatisfied()
    {
        // do nothing.
        return true;
    }
}