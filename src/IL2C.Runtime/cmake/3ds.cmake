# Your custom 3DS.cmake toolchain file

# Include the original devkitPro 3DS.cmake toolchain first
include("$ENV{DEVKITPRO}/cmake/3DS.cmake")

# Now add or override settings as needed

# For example, you can add custom definitions, flags, or variables:

set(IL2C_LIBRARY_NAME_BASE "il2c-gcc-arm-${PLATFORM}-${CONFIGURATION}")

set(TARGET_LIBRARY_NAME "${IL2C_LIBRARY_NAME_BASE}")

# You can override or append things here as necessary

# Optionally, set or override your TARGET_LIBRARY_NAME here or elsewhere
