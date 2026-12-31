# TeknikServisSistemi — Güzel Hosting Linux VDS Kurulum Rehberi

Bu belge, **TeknikServisSistemi** (.NET 10 Web API + MySQL) uygulamasını Ubuntu 24.04 LTS tabanlı bir Linux VDS üzerinde Nginx ters vekil (reverse proxy), `systemd` servisi ve Let's Encrypt TLS sertifikasıyla yayına almak için uçtan uca komut listesidir.

## Ön Koşul
- Güzel Hosting DNS panelinde `dcmarine.com.tr` altında `api` alt alan adı için VDS IP adresine yönlenen **A kaydı** (`api.dcmarine.com.tr`) tanımlanmış olmalıdır.
- Yerel Windows makinesinde `.\publish` klasörü, `ef_migration.sql`, `deploy/api.env.example` ve `deploy/nginx-teknikservis.conf` güncel olmalıdır.

## 1. Sunucu Güncelleme, UFW ve Paket Kurulumu (VDS SSH)

```bash
ssh root@VDS_IP_ADRESI

apt update && apt upgrade -y
apt install -y curl wget unzip software-properties-common ufw nginx certbot python3-certbot-nginx mysql-server

# UFW güvenlik duvarı (5000 ve 3306 portları dışarıya kapalı kalır)
ufw allow OpenSSH
ufw allow 80/tcp
ufw allow 443/tcp
ufw --force enable
ufw status

# Microsoft paket deposu ve .NET 10 ASP.NET Core Runtime
wget [https://packages.microsoft.com/config/ubuntu/$(lsb_release](https://packages.microsoft.com/config/ubuntu/$(lsb_release) -rs)/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb
apt update
apt install -y aspnetcore-runtime-10.0
dotnet --info
