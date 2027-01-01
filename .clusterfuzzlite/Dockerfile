# ClusterFuzzLite build image. The base image's nightly toolchain (RUSTUP_TOOLCHAIN) takes
# precedence over rust-toolchain.toml, which cargo-fuzz needs for the sanitizer flags.
FROM gcr.io/oss-fuzz-base/base-builder-rust@sha256:b8b9f2da8f7e1a987ab1360e952c0a15caf63e028aa5603a6c335acce298a406
COPY . $SRC/privacy-flow
WORKDIR $SRC/privacy-flow
COPY .clusterfuzzlite/build.sh $SRC/
