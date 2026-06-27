# bf2llvm
compile your BrainF**k code in LLVM IR!

## compile and execute

```pwsh
dotnet run bf2llvm.cs <input path> -o <output path>
clang <output path> -o <executable file name>
./<executable file name>
```
