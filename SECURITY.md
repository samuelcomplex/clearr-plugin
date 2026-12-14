# Security policy

Clearr deletes files, so security problems are taken seriously.

## Reporting a problem

Please **don't open a public issue** for a security vulnerability. Report it privately through GitHub instead:
**[Report a vulnerability](https://github.com/samuelcomplex/clearr-plugin/security/advisories/new)**
(or the repository's **Security** tab → **Report a vulnerability**).

## What happens next

| When | What |
|---|---|
| Within **7 days** | You get a reply confirming the report, and whether it's accepted as a vulnerability. |
| Within **30 days** | A fixed release for an accepted vulnerability (sooner for anything that could delete files or expose API keys). If a fix needs longer, you'll hear why and when. |
| After the fix is released | Coordinated disclosure: a GitHub security advisory describes the problem, the affected versions and the fix, and credits you unless you'd rather not be named. A CVE is requested where it applies. |

Please give the fix a chance to ship before disclosing the vulnerability publicly; if 90 days pass without a fix, you're free to publish.

Useful to include: the Clearr version (Dashboard → Plugins), your Jellyfin version, and steps to reproduce.

## Supported versions

Only the latest release gets security fixes. Updates arrive through Jellyfin's plugin catalog.

## How the plugin protects itself

- Its API is only open to Jellyfin administrators; Jellyfin handles sign-in.
- **Deleting:** nothing is deleted unless the mode is **Delete**, checked again before every single item.
  Deleting through Jellyfin (for items Sonarr/Radarr don't manage) is off unless you turn it on.
- The decision logic and its safety tests live in [Clearr](https://github.com/samuelcomplex/clearr), shared by the app and the plugin.
