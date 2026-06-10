Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

$scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$targetDir = Join-Path $env:LOCALAPPDATA 'Programs\Soft Restaurant 607'
$desktopShortcut = Join-Path ([Environment]::GetFolderPath('Desktop')) 'Soft Restaurant 607.lnk'
$startMenuDir = Join-Path $env:APPDATA 'Microsoft\Windows\Start Menu\Programs'
$startMenuShortcut = Join-Path $startMenuDir 'Soft Restaurant 607.lnk'
$websiteUrl = 'https://itsoluclick.com/'
$salesPhone = '1-809-563-9180'

New-Item -ItemType Directory -Force -Path $targetDir | Out-Null
New-Item -ItemType Directory -Force -Path $startMenuDir | Out-Null

Get-ChildItem -Path $targetDir -File -ErrorAction SilentlyContinue | ForEach-Object {
    Remove-Item -LiteralPath $_.FullName -Force
}

$payloadFiles = Get-ChildItem -Path $scriptRoot -File | Where-Object {
    $_.Name -notin @('install.ps1', 'install.cmd')
}

foreach ($file in $payloadFiles) {
    Copy-Item -Path $file.FullName -Destination (Join-Path $targetDir $file.Name) -Force
}

$exePath = Join-Path $targetDir 'SoftRestaurant607.exe'
if (-not (Test-Path $exePath)) {
    [System.Windows.Forms.MessageBox]::Show(
        "No se encontro SoftRestaurant607.exe en el paquete de instalacion.",
        "Instalacion incompleta",
        [System.Windows.Forms.MessageBoxButtons]::OK,
        [System.Windows.Forms.MessageBoxIcon]::Error
    ) | Out-Null
    exit 1
}

$wshShell = New-Object -ComObject WScript.Shell

$desktopLink = $wshShell.CreateShortcut($desktopShortcut)
$desktopLink.TargetPath = $exePath
$desktopLink.WorkingDirectory = $targetDir
$desktopLink.IconLocation = "$exePath,0"
$desktopLink.Save()

$startMenuLink = $wshShell.CreateShortcut($startMenuShortcut)
$startMenuLink.TargetPath = $exePath
$startMenuLink.WorkingDirectory = $targetDir
$startMenuLink.IconLocation = "$exePath,0"
$startMenuLink.Save()

$logoPath = Join-Path $targetDir 'itsoluclick-logo.png'

$form = New-Object System.Windows.Forms.Form
$form.Text = 'Instalacion completada'
$form.StartPosition = 'CenterScreen'
$form.Size = New-Object System.Drawing.Size(640, 360)
$form.FormBorderStyle = 'FixedDialog'
$form.MaximizeBox = $false
$form.MinimizeBox = $false
$form.BackColor = [System.Drawing.Color]::White

$titleLabel = New-Object System.Windows.Forms.Label
$titleLabel.Text = 'Soft Restaurant 607 se instalo correctamente'
$titleLabel.Font = New-Object System.Drawing.Font('Segoe UI', 13, [System.Drawing.FontStyle]::Bold)
$titleLabel.AutoSize = $true
$titleLabel.Location = New-Object System.Drawing.Point(24, 20)

$descriptionLabel = New-Object System.Windows.Forms.Label
$descriptionLabel.Text = 'La aplicacion ya esta disponible y el acceso directo "Soft Restaurant 607" fue creado en el escritorio.'
$descriptionLabel.Font = New-Object System.Drawing.Font('Segoe UI', 9.5)
$descriptionLabel.AutoSize = $false
$descriptionLabel.Size = New-Object System.Drawing.Size(580, 40)
$descriptionLabel.Location = New-Object System.Drawing.Point(24, 55)

$pictureBox = New-Object System.Windows.Forms.PictureBox
$pictureBox.Size = New-Object System.Drawing.Size(500, 90)
$pictureBox.Location = New-Object System.Drawing.Point(24, 105)
$pictureBox.SizeMode = 'Zoom'
if (Test-Path $logoPath) {
    $pictureBox.Image = [System.Drawing.Image]::FromFile($logoPath)
}

$developedByLabel = New-Object System.Windows.Forms.Label
$developedByLabel.Text = 'Desarrollado por itSoluclick SRL'
$developedByLabel.Font = New-Object System.Drawing.Font('Segoe UI', 10.5, [System.Drawing.FontStyle]::Bold)
$developedByLabel.AutoSize = $true
$developedByLabel.Location = New-Object System.Drawing.Point(24, 210)

$websiteLink = New-Object System.Windows.Forms.LinkLabel
$websiteLink.Text = $websiteUrl
$websiteLink.Font = New-Object System.Drawing.Font('Segoe UI', 10)
$websiteLink.AutoSize = $true
$websiteLink.Location = New-Object System.Drawing.Point(24, 242)
$websiteLink.add_LinkClicked({
    Start-Process $websiteUrl
})

$phoneLabel = New-Object System.Windows.Forms.Label
$phoneLabel.Text = "Telefono de ventas: $salesPhone"
$phoneLabel.Font = New-Object System.Drawing.Font('Segoe UI', 10)
$phoneLabel.AutoSize = $true
$phoneLabel.Location = New-Object System.Drawing.Point(24, 272)

$okButton = New-Object System.Windows.Forms.Button
$okButton.Text = 'Aceptar'
$okButton.Size = New-Object System.Drawing.Size(110, 32)
$okButton.Location = New-Object System.Drawing.Point(494, 280)
$okButton.Add_Click({ $form.Close() })

$form.Controls.AddRange(@(
    $titleLabel,
    $descriptionLabel,
    $pictureBox,
    $developedByLabel,
    $websiteLink,
    $phoneLabel,
    $okButton
))
$form.AcceptButton = $okButton

[void]$form.ShowDialog()

if ($pictureBox.Image) {
    $pictureBox.Image.Dispose()
}
