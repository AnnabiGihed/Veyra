# Deploy and recover Veyra

Use this page to prepare the shared server, publish a release and restore the
data. [ADR-0019](../adr/0019-publish-on-the-shared-server-through-github-actions.md)
explains the design. No step has run on a real server or on GitHub yet. Treat
the first deployment as a rehearsal, without real users.

Run the server commands in `bash` on the server, with an account that may use
`sudo`.

## Prepare the server

Do this before the first merge to `main`, because each merge deploys.

1. Decide on the server's memory. Veyra uses up to 928 MB. The first
   deployment is refused below 1,200 MB of available memory or 5 GB of free
   disk.
1. Point these names to the server: `veyra.pivotsoftwares.com`,
   `api.veyra.pivotsoftwares.com` and `admin.veyra.pivotsoftwares.com`.
1. Make a deployment key on your own computer. Leave its passphrase empty.

   ```bash
   ssh-keygen -t ed25519 -f veyra-deploy -C veyra-deploy
   ```

1. Create a GitHub token that can only read packages (`read:packages`).
1. Copy the `deploy` folder and `veyra-deploy.pub` to the server. Then run
   the preparation there and enter the token when it asks.

   ```bash
   sudo apt install age
   sudo bash deploy/server/provision.sh --deploy-key veyra-deploy.pub
   ```

The script changes only what belongs to Veyra. It adds one marked block to the
shared Caddyfile and restores the previous file when Caddy rejects it. Run it
again after a change in `deploy/server`, `deploy/site` or
`deploy/veyra.Caddyfile`. A deployment does not update those files.

## Set up Google sign-in

1. Create one Google Cloud project for production and one for development.
1. In each project, create a web client for the phone app, a web client for
   the admin site, and an Android client. The Android client needs the package
   name and the fingerprint of the key that signs that build.
1. Give the admin client the redirect address
   `https://admin.veyra.pivotsoftwares.com/signin-pivot-google`.
1. Write the production values into these files in
   `/opt/apps/veyra/secrets/app`:

   - `google_client_id`: the web client of the phone app.
   - `google_web_client_id`: the client of the admin site.
   - `google_web_client_secret`: the secret of the admin client.
   - `google_staff_subject`: the Google subject ID of the staff account.

A deployment is refused while one of the first three files is empty.

## Set up the Android signing key

Phones refuse an update that is signed with another key. Losing this key means
that everyone has to install the app again.

1. Make the key on your own computer and store it, with its passwords, in two
   safe places.

   ```bash
   keytool -genkeypair -keystore veyra-release.jks -alias veyra \
     -keyalg RSA -keysize 4096 -validity 10000
   ```

1. Read the SHA-256 fingerprint of the certificate.

   ```bash
   keytool -list -v -keystore veyra-release.jks -alias veyra
   ```

1. Encode the key file for GitHub.

   ```bash
   base64 -w 0 veyra-release.jks > veyra-release.b64
   ```

1. Delete `veyra-release.b64` after you have stored its content as a secret.

## Set up GitHub

1. Protect `main`. Require a pull request and the checks of the `Back end`,
   `Android APK` and `.NET` workflows.
1. Create the environment `production` and allow it for `main` only.
1. Add these values:

| Name | Kind | Value |
| --- | --- | --- |
| `DEPLOY_SSH_KEY` | Secret of `production` | Content of `veyra-deploy` |
| `DEPLOY_HOST` | Variable of `production` | Address of the server |
| `DEPLOY_KNOWN_HOSTS` | Variable of `production` | Host key of the server |
| `ANDROID_KEYSTORE_BASE64` | Repository secret | The encoded key file |
| `ANDROID_KEYSTORE_PASSWORD` | Repository secret | Password of the key file |
| `ANDROID_KEY_ALIAS` | Repository secret | `veyra` |
| `ANDROID_KEY_PASSWORD` | Repository secret | Password of the key |
| `APK_ARTIFACT_PASSPHRASE` | Repository secret | A new random passphrase |
| `ANDROID_CERT_SHA256` | Repository variable | The certificate fingerprint |
| `GOOGLE_WEB_CLIENT_ID` | Repository variable | The `google_client_id` |
| `GOOGLE_DEVELOPMENT_WEB_CLIENT_ID` | Repository variable | Development ID |
| `VEYRA_RELEASE_CHANNEL` | Repository variable | `private-test` |

Compare the host key with the one shown on the server before you store it.

```bash
ssh-keyscan -t ed25519 <server address>
ssh-keygen -lf /etc/ssh/ssh_host_ed25519_key.pub
```

## Set up the backups

These settings are optional
([ADR-0021](../adr/0021-release-publicly-without-off-server-backups.md)).
Without them the dumps stay on the server only, and losing the server loses
all data.

1. Make the recovery key on a computer that is not the server. Keep the
   private file offline, in two places.

   ```bash
   age-keygen -o veyra-recovery.key
   ```

1. Create a private bucket in the EU with another provider than the server's.
   Turn on object lock, and delete objects after the approved retention time.
1. Create an access key that can only add objects to that bucket.
1. Write the settings into these files in `/opt/apps/veyra/secrets/backup`:
   `age_recipient` (the public key), `s3_url` (the `https` address of the
   bucket), `s3_region`, `s3_access_key_id` and `s3_secret_access_key`.
1. After the first deployment, check both copies.

   ```bash
   sudo veyra-backup dump
   sudo veyra-recovery-record push
   sudo veyra-backup status
   ```

1. Tell people about these copies on the account deletion page and in the
   privacy notice. The page describes only the dumps on the server.

These timers run afterwards, in Brussels time:

- **Dump:** 01:15 and 13:15 every day.
- **Record of deletions, withdrawals and opt-outs:** every five minutes.
- **Restore test on the server:** 05:45 on the second day of each month.

To hear about a backup that stops working, create a check for each timer at a
monitoring service that expects regular calls. Write the addresses into
`deadman_dump_url`, `deadman_record_url` and `deadman_restore_url` in
`/opt/apps/veyra/secrets`. They are optional, but a failed backup shows only in
the server's journal without them.

Dumps on the server are kept for 7 days. Dumps made before a deployment are
kept for 30 days, five at most. Safety dumps of a restore are kept for 30 days.
The newest regular dump stays longer when no newer one can be written.

## Publish a release

1. Merge the pull request into `main`.
1. The `Back end` workflow tests the images, publishes them and deploys them.
   The server dumps the database before it migrates. It restores the previous
   release when a health check fails.
1. The `Android APK` workflow waits for that deployment. It then creates the
   release on the Releases page of the repository.
1. Open that page on a test phone, tap `Veyra.apk` and install it.

The release is named `v1.0.<run number>`. The last number counts the runs of
the workflow, so it can skip numbers. The changelog groups these builds under
one version.

`VEYRA_RELEASE_CHANNEL` decides who sees the release:

| Value | Release | Who can download the APK |
| --- | --- | --- |
| `private-test` | Draft | Maintainers who are signed in to GitHub |
| `preview` | Pre-release | Everyone, when the repository is public |
| `public` | Latest release | Everyone |

A change of the value counts from the next release. A draft that exists stays
a draft until you publish it on its page. Any other value, or no value, also
creates a draft.

A deployment between 02:00 and 05:30 is refused, because the nightly jobs run
then. When it was refused, rerun the `Deploy to the server` job first, and the
`Publish the release` job after it.

The workflow also refuses a commit that is older than the running release. Use
[a rollback](#roll-back) to go back.

After the second release, prove the rollback. Run the `Back end` workflow by
hand with `drill` selected. It passes only when the server rolls back.

### Release to the public

The workflow does not check these points. Look at each of them before you
change `VEYRA_RELEASE_CHANNEL` to `public`:

- The checks in the [release scope](../reference/release-scope.md) are done.
- The privacy notice and the account deletion page have approved text.

Off-server backups are not required. `sudo veyra-backup status` prints
`public-ready: no` while they are missing, or older than 14 hours for the dump,
70 minutes for the record and 100 days for the restore drill. That line blocks
no release.

## Roll back

```bash
sudo veyra-deploy-root status
sudo veyra-deploy-root rollback
```

A rollback starts the previous images and keeps the migrated database. When
the previous release cannot use that database, publish a correction instead.

The rollback is refused when the newer release removed database rights that
the previous one had. The command lists those rights. It is also refused when
the rights cannot be compared, for example after a table was renamed. If the
previous release can work with the database, override the refusal:

```bash
sudo veyra-deploy-root rollback force
```

After a restore, you cannot roll back to a release that is newer than the
restored one.

## Restore the database

A dump is older than the latest deletions and withdrawals. The restore command
applies the record of those choices before it starts Veyra. Never start Veyra
on a restored database in another way.

### Get the files from this server

Without off-server storage, the dumps in `/opt/apps/veyra/backups` are the
only ones. You can use them while the server and its database still answer.

1. List the dumps and copy the newest one from before the problem. The dumps
   made before a deployment are in the folder `pre-deploy`. When the name ends
   in `.age`, decrypt the file as in the next section instead of copying it.

   ```bash
   sudo ls -lt /opt/apps/veyra/backups /opt/apps/veyra/backups/pre-deploy
   sudo cp /opt/apps/veyra/backups/<dump>.dump /root/veyra.dump
   ```

1. Export the record of the current database.

   ```bash
   sudo veyra-recovery-record export /root/record.csv
   ```

1. Continue with [the same server](#restore-on-the-same-server).

### Get the files from off-server storage

1. If you move to another server and the old database still answers, stop
   Veyra there first and keep it stopped. Then export its record. A choice
   that someone makes after the export would be lost. On the same server, the
   restore command does this itself.

   ```bash
   sudo docker compose -p veyra stop veyra-api veyra-jobs veyra-web
   sudo veyra-recovery-record export /root/record.csv
   ```

1. Download the newest `dumps/` object, and the newest `recovery/` object made
   before the restore. You do not need the second one when you exported the
   record.
1. Decrypt them where the private key is kept.

   ```bash
   age -d -i veyra-recovery.key -o veyra.dump <dump>.dump.age
   age -d -i veyra-recovery.key -o record.csv <record>.csv.age
   ```

1. Copy `veyra.dump` and `record.csv` to `/root` on the server.

### Restore on the same server

The running release must be the one that wrote the dump, or a newer one.

1. Rehearse. This restores the files in a temporary database and leaves the
   real one alone. It also removes what an interrupted restore left behind.

   ```bash
   sudo veyra-restore /root/veyra.dump /root/record.csv
   ```

1. Restore. The command joins the record of the current database with yours,
   makes a safety dump in `/opt/apps/veyra/backups/safety`, and then replaces
   the database. Everyone has to sign in again.

   ```bash
   sudo veyra-restore /root/veyra.dump /root/record.csv --commit
   ```

   When the current database is too damaged to read or dump, add
   `--without-safety-dump` at the end. You lose all data that is only in the
   current database. Deletions, withdrawals and opt-outs made after your
   record was exported can come back, so check them by hand.

1. Check the result and the timers, and delete the files.

   ```bash
   sudo veyra-deploy-root status
   systemctl list-timers 'veyra-*'
   sudo rm -f /root/veyra.dump /root/record.csv
   ```

When a step fails before the data is restored, solve the reported problem and
run the same command again. Keep the record file, and do not start a container
by hand. Until the data is restored, the server refuses deployments and
rollbacks and stores no dump or record.

When only the health checks fail, the data is already correct and the timers
run again. Do not repeat the restore, because that undoes everything written
since. When the cause is on the server, fix it and start Veyra again:

```bash
sudo veyra-deploy-root start
```

When the cause is in the release, deploy a correction. The command refuses a
second restore unless you add `--again`, until Veyra has started healthy.

After a restore, some users have to give a consent again or switch a feature
on again. This happens when they first withdrew it, and then gave it again
after the dump was made. The restore always keeps the withdrawal.

The server keeps a safety dump for 30 days. `sudo veyra-backup status` lists
them. To go back to one, decrypt it as in
[the off-server steps](#get-the-files-from-off-server-storage) when its name
ends in `.age`, and restore it with the same commands and `--again`.

### Restore on a new server

You need a dump and a record that are not on the lost server.

1. [Prepare the server](#prepare-the-server), but run the preparation with
   `--for-restore`. The server then stores no backup of its empty database.

   ```bash
   sudo bash deploy/server/provision.sh --deploy-key veyra-deploy.pub --for-restore
   ```

1. Copy the Google and backup files from your own records to
   `/opt/apps/veyra/secrets`.
1. Install the release that wrote the dump, or a newer one. The command ends
   with exit code 4 and starts no part of Veyra, because it waits for the data.

   ```bash
   sudo veyra-deploy-root deploy sha-<12 characters of the commit> force
   ```

1. Follow the steps for [the same server](#restore-on-the-same-server).

When the `Back end` workflow installs the release instead, its deployment job
fails with the same message. Rerun that job after the restore.

### Practise every quarter

These steps need off-server storage. Restore an object from the bucket on a
separate server without public access.
It needs the same preparation as a new server.

1. Follow the steps for [a new server](#restore-on-a-new-server), with the
   commit of the live server. Leave every file in
   `/opt/apps/veyra/secrets/backup` and the three `deadman` files empty, so
   that this server never writes to the production bucket.
1. Measure how long it takes. The proposed goals are 24 hours of lost data at
   most and eight hours to recover.
1. Record the drill on the live server.

   ```bash
   sudo veyra-backup drill-passed dumps/dump-<time>.dump.age
   ```

1. Destroy the drill server. It holds real personal data.

Ignore the health lines of `veyra-deploy-root status` on the drill server. They
use the public names, so they describe production.

## Replace a key

- **Token signing key:** run
  `sudo bash deploy/server/provision.sh --rotate-signing-key`. Tokens of the
  replaced key stay valid until they expire. Do not rotate again before that.
- **Deployment key:** make a new key, run the preparation again with its
  public file, and replace `DEPLOY_SSH_KEY`.
- **Android key:** it cannot be replaced for installed apps.

## Operate degraded services

- Watch `https://api.veyra.pivotsoftwares.com/health/ready` from outside the
  server. Also watch disk, memory, backup age and the age of the last import.
- If a price feed is late, keep its dates visible and retry only the failed
  import. See [catalog and price operations](operate-the-catalog.md).
- If eligibility, privacy or exposure is uncertain, turn the affected part
  off. Keep operational evidence without health records.
