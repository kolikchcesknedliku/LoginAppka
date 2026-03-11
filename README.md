# Appka pro správu uživatelů s přihlašováním, hashováním hesel a XML serializací C:

# Výchozí přihlášení

-uživatel: admin
-heslo: admin123


# Struktura projektu

LoginApp:
-Models
    -User.cs
    -Admin.cs
-Storage
    -XmlStorage.cs
-Forms
    -LoginForm.cs
    -MainForm.cs
    -ChangePasswordForm.cs
    -AdminForm.cs
    -Program.cs
    -LoginApp.csproj


# První inicializace bashi:
git init
git add .
git commit -m "První verze LoginApp"
git remote add origin https://github.com/TVOJE_JMENO/LoginApp.gi
git push -u origin main


# Každá další změna v bashi:
git add .
git commit -m "Popis změny"
git push

