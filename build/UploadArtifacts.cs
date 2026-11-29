// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.

using Fallout.Common.CI.GitHubActions;
using Fallout.Common.CI.GitHubActions.Configuration;
using Fallout.Common.IO;

namespace BuildScript;

internal sealed partial class Build
    : IConfigureGitHubActions
{
    public void ConfigureSteps(GitHubActionsStepPipeline pipeline)
        => pipeline.Insert(
            GitHubActionsStepPosition.PostRun,
            new GitHubActionsCustomStep
            {
                Name = "Publish: TUnit Test Report",
                Uses = "actions/upload-artifact@v7",
                With = new Dictionary<string, string>
                {
                    ["name"] = "TUnit Test Report",
                    ["path"] = RootDirectory.GetUnixRelativePathTo(
                        ArtifactsDirectory / "tunit/merged-report.html"),
                    ["archive"] = "false",
                },
            });
}