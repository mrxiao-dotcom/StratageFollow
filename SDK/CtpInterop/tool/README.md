解压pexports-0.47-mingw32-bin.tar.xz，使用里面的pexports.exe工具

执行命令 pexports thosttraderapi_se.dll > thosttraderapi_se.def

修改 thosttraderapi_se.def里面LIBRARY后面的dll名称。

打开vs的命令工具，执行下面的命令

lib /def:thosttraderapi_se.def /machine:x64 /out:thosttraderapi_se.lib

修改原本thosttraderapi_se.dll 名字，把thosttraderapi_se.lib拷贝替换，进行编译