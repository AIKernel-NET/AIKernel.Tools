# aik で製品とアドオンを導入する

.NET 11 用の aik 0.4.0 ローカル候補と Monolith 0.0.0 を使用します。運用者が所有する既存ディレクトリを `AIKERNEL_VFS_ROOT` に設定し、Monolith にも同じルートを渡します。

```shell
aik repo add products https://packages.example.org/catalog.json
aik repo add nuget.approved https://packages.example.org/nuget.json
aik repo add pypi.approved https://packages.example.org/wheels.json
aik repo list
aik install Example.Digest:last
aik packages
```

登録順が取得元の優先順です。`last` は全製品カタログの安定版のうち最新の版を選びます。その版を複数箇所から取得できる場合は最初に登録した取得元を選びます。同じ版のSHA-256が異なる場合は `RepositoryHashConflict` で取得を中止します。プレリリースは `aik install products/Example.Digest:2.0.0-rc.1` のように明示します。wheel は版を固定し、運用者が対象環境で受け入れるタグを `AIKERNEL_PACKAGE_WHEEL_TAGS` にカンマ区切りで設定します（例 `py3-none-any`）。

## カタログ

カタログの発行者は本文の全バイトに対応する署名を、カタログのURL末尾に `.sig.json` を加えた場所に置きます。運用者はリポジトリIDと公開鍵、失効状態を対応づけたローカル信頼ファイルの絶対パスを `AIKERNEL_CATALOG_TRUST_FILE` に設定します。秘密鍵は発行者の鍵管理サービスまたはオフライン保管庫に置きます。鍵を更新するときは、新しい公開鍵を利用側に配備してから署名を切り替え、旧鍵を失効させます。署名検証に失敗すると本文の取得前に停止し、署名と本文のダイジェストが異なる場合は配布物の取得前に停止します。署名形式と信頼ファイルのキー名は `AIKernel.Contracts.PackageManagement` 同梱のREADMEに記載しています。

発行時は次のコマンドで公開鍵と署名鍵の対応を確認し、署名ファイルを出力できます。署名鍵の参照先は運用者が用意します。

```shell
python scripts/sign_package_catalog.py catalog.json --repository products --public-key catalog-public.pem --signing-key "$CATALOG_SIGNING_KEY_REF"
```

各 URL には UTF-8 JSON を配置します。以下は構造例です。サイズと SHA-256 は配布するアーカイブの実測値を使います。

```json
{
  "schemaVersion": 1,
  "catalogVersion": "2026-12-05",
  "packages": [{
    "id": "Example.Digest",
    "versions": [{
      "version": "1.0.0",
      "dependencies": [{
        "id": "Example.Library",
        "source": {"kind": "nuget", "id": "nuget.approved"},
        "version": {"kind": "exact", "value": "1.0.0"}
      }],
      "artifact": {
        "url": "https://packages.example.org/releases/digest.zip",
        "format": "zip",
        "sizeBytes": 12345,
        "sha256": "<64 lowercase hexadecimal characters>"
      }
    }]
  }]
}
```

製品には `zip`、`nuget.` で始まる登録先には `nupkg`、`pypi.` で始まる登録先には `wheel` を指定します。依存関係は推移分も含めてカタログに明記します。NuGet・PyPI 用の JSON は運用者が管理する配布物の一覧です。公開レジストリの検索、pip によるインストール、インストールスクリプトの実行は対象外です。取得先にはカタログと同じ HTTPS オリジンを使えます。NuGet は api.nuget.org、PyPI は files.pythonhosted.org の公式配布物も参照できます。

`aik packages` の各レコードには InstallationId と依存する InstallationId が入ります。依存先を先にマウントし、製品をマウントします。パスは論理 VFS の絶対パスです。

```shell
aik mount <dependency-installation-id> /library
aik mount <product-installation-id> /digest
aik mounts
aik unmount <product-mount-id>
aik remove <product-installation-id>
```

VFS の `packages` 以下でハッシュ単位に実体を共有します。導入記録には出所、カタログと配布物の SHA-256、依存先を残します。アーカイブと展開サイズの上限はそれぞれ 128 MiB です。Capability の使用には、運用者が別途設定する Monolith のパッケージ承認が必要です。
