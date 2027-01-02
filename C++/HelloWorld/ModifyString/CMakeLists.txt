add_executable(ModifyString ModifyString.cpp)

if(MSVC)
  target_compile_options(ModifyString PRIVATE /permissive- /sdl)
endif()
