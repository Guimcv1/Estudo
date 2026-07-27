#Criar um projeto de console

dotnet new console -o projeto1

#Criar um projeto com tela

dotnet new web -o projeto1

caminho do dotnet, para conseguir funcionar com o binario de instalação --->>>>

$dotnetPath = "$env:USERPROFILE\AppData\Local\Microsoft\dotnet"
[Environment]::SetEnvironmentVariable("PATH", "$dotnetPath;$([Environment]::GetEnvironmentVariable('PATH', 'User'))", 'User')
$env:PATH = "$dotnetPath;$env:PATH"

