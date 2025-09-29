#!/bin/sh

Platform="3DS"

if [ $# != 1 ]; then
  Configuration=Debug
else
  Configuration=$1
fi

cd src/IL2C.Runtime

rm -rf build.cmake

if [ ! -d lib ]; then
  mkdir lib
fi

mkdir build.cmake
cd build.cmake

# ================================================================================

echo ""
echo "///////////////////////////////////////////////"
echo "// Build IL2C.Runtime (3DS-$Configuration)"
echo ""

mkdir gcc-arm-$Platform-$Configuration
cd gcc-arm-$Platform-$Configuration

cmake -G "Ninja" -DCMAKE_TOOLCHAIN_FILE=../../cmake/3ds.cmake -DPLATFORM=$Platform -DCONFIGURATION=$Configuration ../..
cmake --build .

cd ..

cd ..
cd ..
