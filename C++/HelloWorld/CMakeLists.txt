cmake_minimum_required(VERSION 3.20)

project(HelloWorld LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 20)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_CXX_EXTENSIONS OFF)

if(MSVC)
  add_compile_definitions(UNICODE _UNICODE)
endif()

add_subdirectory(HelloWorld)
add_subdirectory(HelloLoops)
add_subdirectory(CountChars)
add_subdirectory(ModifyString)
