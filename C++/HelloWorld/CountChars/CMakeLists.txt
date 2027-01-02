add_executable(CountChars CountChars.cpp)

if(MSVC)
  target_compile_options(CountChars PRIVATE /permissive- /sdl)
endif()
