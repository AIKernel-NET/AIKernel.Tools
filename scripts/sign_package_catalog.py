"""Sign a repository catalog using an operator-configured OpenSSL signing key or provider URI."""
import argparse
import base64
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess
import tempfile


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("catalog", type=Path)
    parser.add_argument("--repository", required=True)
    parser.add_argument("--public-key", required=True, type=Path, help="P-256 public key PEM")
    parser.add_argument("--signing-key", required=True, help="OpenSSL signing key reference (no passphrases)")
    parser.add_argument("--openssl", default="openssl")
    args = parser.parse_args()
    if not re.fullmatch(r"[A-Za-z0-9][A-Za-z0-9_.-]{0,127}", args.repository):
        parser.error("invalid repository ID")

    def openssl(*options, data=None):
        return subprocess.run([args.openssl, *options], input=data, stdout=subprocess.PIPE, check=True).stdout

    spki = openssl("pkey", "-pubin", "-in", args.public_key, "-outform", "DER")
    # Match the named curve required by the verifier, independently of the private key backend.
    info = openssl("ec", "-pubin", "-in", args.public_key, "-text", "-noout")
    if b"ASN1 OID: prime256v1" not in info.splitlines():
        parser.error("expected a named P-256 public key")
    digest = hashlib.sha256(args.catalog.read_bytes()).hexdigest()
    message = f"AIKernel.catalog.v1\n{args.repository}\n{digest}\n".encode("utf-8")
    signature = openssl("dgst", "-sha256", "-sign", args.signing_key, data=message)
    with tempfile.TemporaryDirectory() as work:
        signature_path = Path(work) / "signature.der"
        signature_path.write_bytes(signature)
        openssl("dgst", "-sha256", "-verify", args.public_key, "-signature", signature_path, data=message)

    envelope = {"algorithm": "ES256", "keyId": hashlib.sha256(spki).hexdigest(), "sha256": digest,
                "signature": base64.b64encode(signature).decode("ascii")}
    destination = args.catalog.with_name(args.catalog.name + ".sig.json")
    with tempfile.NamedTemporaryFile(dir=destination.parent, delete=False, mode="w", encoding="utf-8") as output:
        temporary = Path(output.name)
        try:
            json.dump(envelope, output, separators=(",", ":"))
            output.close()
            os.replace(temporary, destination)
        finally:
            temporary.unlink(missing_ok=True)


if __name__ == "__main__":
    main()

