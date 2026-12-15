# Libera a porta 5008 no Firewall do Windows SOMENTE para redes privadas (a rede de casa),
# para acessar o Isekai pelo notebook. Rode uma vez, como Administrador.
#requires -RunAsAdministrator
$ErrorActionPreference = 'Stop'

$nome = 'Isekai Desnecessario (rede local)'
if (Get-NetFirewallRule -DisplayName $nome -ErrorAction SilentlyContinue) {
    Write-Host "Regra '$nome' ja existe."
} else {
    New-NetFirewallRule -DisplayName $nome -Direction Inbound -Protocol TCP -LocalPort 5008 -Action Allow -Profile Private | Out-Null
    Write-Host "Regra criada: porta 5008 liberada em redes privadas."
}

$perfis = Get-NetConnectionProfile
$perfis | Format-Table Name, InterfaceAlias, NetworkCategory
if ($perfis.NetworkCategory -notcontains 'Private') {
    Write-Warning "Sua rede atual nao esta como 'Privada'. Mude em Configuracoes > Rede e Internet > (sua rede) > Perfil de rede: Privada."
}

$ips = Get-NetIPAddress -AddressFamily IPv4 | Where-Object { $_.PrefixOrigin -in 'Dhcp','Manual' -and $_.IPAddress -notlike '169.*' }
Write-Host "`nNo notebook, acesse:"
$ips | ForEach-Object { Write-Host "  http://$($_.IPAddress):5008" }
Write-Host "  http://${env:COMPUTERNAME}:5008"
