cmake_minimum_required(VERSION 3.20)

project(SumIf357 LANGUAGES CXX)

add_executable(SumIf357 SumIf357.cpp)
target_compile_features(SumIf357 PRIVATE cxx_std_11)
set_target_properties(SumIf357 PROPERTIES CXX_EXTENSIONS OFF)

if(MSVC)
    target_compile_options(SumIf357 PRIVATE /W3 /sdl /permissive-)
endif()
