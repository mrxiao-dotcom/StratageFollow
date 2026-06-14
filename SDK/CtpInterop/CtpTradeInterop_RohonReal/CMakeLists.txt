# CMakeList.txt: CtpInterop 的 CMake 项目，在此处包括源代码并定义
# 项目特定的逻辑。
#

if (CMAKE_HOST_WIN32)
    set(WINDOWS 1)
elseif (CMAKE_HOST_UNIX)
    set(LINUX 1)
endif ()

if (WINDOWS)
     if (CMAKE_CL_64)
         message("配置WINDOWS x64路径")
         include_directories("../tradeapi_se_rohonreal/winx64")
         link_directories("../tradeapi_se_rohonreal/winx64")
     else ()
         message("配置WINDOWS x86路径")
         include_directories("../tradeapi_se_rohonreal/winx86")
         link_directories("../tradeapi_se_rohonreal/winx86")
     endif ()
     
elseif (LINUX)
    message("配置LINUX 路径")
    include_directories("../tradeapi_se_rohonreal/linux64")
    link_directories("../tradeapi_se_rohonreal/linux64")
endif ()


# 将源代码添加到此项目的可执行文件。
add_library (CtpInterop_rohonreal SHARED "../CtpTradeInterop/CtpTradeInterop.cpp" "../CtpTradeInterop/CtpTradeInterop.h" "../CtpTradeInterop/AgentTradeSpi.h" "../CtpTradeInterop/AgentTradeSpi.cpp")

if (WINDOWS)
     target_link_libraries(CtpInterop_rohonreal thosttraderapi_se)
elseif (LINUX)
    target_link_libraries(CtpInterop_rohonreal thosttraderapi_se_rohonreal)
endif ()


if (CMAKE_VERSION VERSION_GREATER 3.12)
  set_property(TARGET CtpInterop_rohonreal PROPERTY CXX_rohonreal 20)
endif()

# TODO: 如有需要，请添加测试并安装目标。
if (WINDOWS)
    INSTALL(TARGETS CtpInterop_rohonreal RUNTIME DESTINATION bin)
elseif (LINUX)
    INSTALL(TARGETS CtpInterop_rohonreal LIBRARY DESTINATION bin)
endif ()