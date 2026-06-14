# CMakeList.txt: CtpInterop 的 CMake 项目，在此处包括源代码并定义
# 项目特定的逻辑。
#

add_compile_definitions(CTP_STANDARD=1)

if (CMAKE_HOST_WIN32)
    set(WINDOWS 1)
elseif (CMAKE_HOST_UNIX)
    set(LINUX 1)
endif ()

if (WINDOWS)
     if (CMAKE_CL_64)
         message("配置WINDOWS x64路径")
         include_directories("../tradeapi_se/winx64")
         link_directories("../tradeapi_se/winx64")
     else ()
         message("配置WINDOWS x86路径")
         include_directories("../tradeapi_se/winx86")
         link_directories("../tradeapi_se/winx86")
     endif ()
     
elseif (LINUX)
    message("配置LINUX 路径")
    include_directories("../tradeapi_se/linux64")
    link_directories("../tradeapi_se/linux64")
endif ()

# 将源代码添加到此项目的可执行文件。
add_library (CtpInterop SHARED "CtpTradeInterop.cpp" "CtpTradeInterop.h" "AgentTradeSpi.h" "AgentTradeSpi.cpp" )

target_link_libraries(CtpInterop thosttraderapi_se)

if (CMAKE_VERSION VERSION_GREATER 3.12)
  set_property(TARGET CtpInterop PROPERTY CXX 20)
endif()

# TODO: 如有需要，请添加测试并安装目标。
if (WINDOWS)
    INSTALL(TARGETS CtpInterop RUNTIME DESTINATION bin)
elseif (LINUX)
    INSTALL(TARGETS CtpInterop LIBRARY DESTINATION bin)
endif ()
