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

# Každá další změna v bashi:
git add .
git commit -m "Popis změny"
git push

