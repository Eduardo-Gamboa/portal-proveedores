# =============================================
# Script PowerShell para Prueba de Concurrencia
# Ejecuta múltiples queries SQL en paralelo (verdaderamente simultáneos)
# =============================================

# Configuración de conexión
$Server = "localhost"
$Database = "PBAQATS"
$Username = "sa"
$Password = "SQLAdmin01"

# Función para ejecutar query en paralelo
function Invoke-SqlQueryParallel {
    param(
        [string]$Query,
        [string]$JobName
    )

    $ScriptBlock = {
        param($srv, $db, $usr, $pwd, $qry, $name)

        $connectionString = "Server=$srv;Database=$db;User Id=$usr;Password=$pwd;TrustServerCertificate=True;"

        try {
            $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
            $command = $connection.CreateCommand()
            $command.CommandText = $qry
            $command.CommandTimeout = 30

            $connection.Open()
            $startTime = Get-Date

            Write-Host "[$name] Iniciando en: $($startTime.ToString('HH:mm:ss.fff'))" -ForegroundColor Cyan

            $reader = $command.ExecuteReader()
            $results = @()

            while ($reader.Read()) {
                $row = @{}
                for ($i = 0; $i -lt $reader.FieldCount; $i++) {
                    $row[$reader.GetName($i)] = $reader.GetValue($i)
                }
                $results += New-Object PSObject -Property $row
            }

            $reader.Close()
            $connection.Close()

            $endTime = Get-Date
            $duration = ($endTime - $startTime).TotalMilliseconds

            Write-Host "[$name] Finalizado en: $($endTime.ToString('HH:mm:ss.fff')) (Duración: $duration ms)" -ForegroundColor Green

            return @{
                JobName = $name
                StartTime = $startTime
                EndTime = $endTime
                Duration = $duration
                Results = $results
                Success = $true
            }
        }
        catch {
            Write-Host "[$name] ERROR: $_" -ForegroundColor Red
            return @{
                JobName = $name
                Success = $false
                Error = $_.Exception.Message
            }
        }
    }

    Start-Job -ScriptBlock $ScriptBlock -ArgumentList $Server, $Database, $Username, $Password, $Query, $JobName -Name $JobName
}

# =============================================
# PRUEBA 4: Concurrencia (2 usuarios, UUIDs diferentes)
# =============================================
function Test-Prueba4-ConcurrenciaUUIDs {
    Write-Host "`n========================================" -ForegroundColor Yellow
    Write-Host "PRUEBA 4: Concurrencia - UUIDs Diferentes" -ForegroundColor Yellow
    Write-Host "========================================`n" -ForegroundColor Yellow

    # Limpiar datos previos
    $cleanupQuery = "DELETE FROM gts_pp_Facturas WHERE UUID IN ('TEST-UUID-A', 'TEST-UUID-B')"
    sqlcmd -S $Server -U $Username -P $Password -d $Database -Q $cleanupQuery -h -1

    $queryA = @"
EXEC [dbo].[GTS_PRC_GuardarFactura]
    @UUID = 'TEST-UUID-A',
    @RutaXml = 'C:\temp\userA.xml',
    @RutaPdf = 'C:\temp\userA.pdf',
    @NoOrdenes = '["4500001111"]',
    @JsonComparacion = '[]',
    @JsonComprobante = '{}',
    @DocumentoIdSAP = ''
"@

    $queryB = @"
EXEC [dbo].[GTS_PRC_GuardarFactura]
    @UUID = 'TEST-UUID-B',
    @RutaXml = 'C:\temp\userB.xml',
    @RutaPdf = 'C:\temp\userB.pdf',
    @NoOrdenes = '["4500002222"]',
    @JsonComparacion = '[]',
    @JsonComprobante = '{}',
    @DocumentoIdSAP = ''
"@

    # Ejecutar en paralelo
    Write-Host "Iniciando ejecución paralela..." -ForegroundColor Cyan
    $jobA = Invoke-SqlQueryParallel -Query $queryA -JobName "Usuario_A"
    $jobB = Invoke-SqlQueryParallel -Query $queryB -JobName "Usuario_B"

    # Esperar a que ambos terminen
    Write-Host "`nEsperando a que ambos jobs terminen...`n" -ForegroundColor Yellow
    $jobA, $jobB | Wait-Job | Out-Null

    # Obtener resultados
    $resultA = Receive-Job -Name "Usuario_A"
    $resultB = Receive-Job -Name "Usuario_B"

    # Limpiar jobs
    Remove-Job -Name "Usuario_A", "Usuario_B"

    # Verificar resultados
    Write-Host "`n--- ANÁLISIS DE RESULTADOS ---" -ForegroundColor Yellow

    if ($resultA.Success -and $resultB.Success) {
        $timeDiff = [Math]::Abs(($resultA.StartTime - $resultB.StartTime).TotalMilliseconds)
        Write-Host "✅ Ambos queries se ejecutaron correctamente" -ForegroundColor Green
        Write-Host "Diferencia de inicio: $timeDiff ms" -ForegroundColor Cyan

        if ($timeDiff -lt 100) {
            Write-Host "✅ Ejecución VERDADERAMENTE SIMULTÁNEA (< 100ms)" -ForegroundColor Green
        }
    }

    # Verificar en BD
    $verifyQuery = @"
SELECT UUID, FechaCompracion,
       DATEDIFF(MILLISECOND, LAG(FechaCompracion) OVER (ORDER BY FechaCompracion), FechaCompracion) as DiferenciaMs
FROM gts_pp_Facturas
WHERE UUID IN ('TEST-UUID-A', 'TEST-UUID-B')
ORDER BY FechaCompracion
"@

    Write-Host "`n--- REGISTROS EN BD ---" -ForegroundColor Yellow
    sqlcmd -S $Server -U $Username -P $Password -d $Database -Q $verifyQuery -s "|"

    # Verificar que no hay duplicados
    $countQuery = "SELECT COUNT(*) as Total FROM gts_pp_Facturas WHERE UUID IN ('TEST-UUID-A', 'TEST-UUID-B')"
    $count = sqlcmd -S $Server -U $Username -P $Password -d $Database -Q $countQuery -h -1

    if ($count -eq 2) {
        Write-Host "`n✅ PRUEBA 4 EXITOSA: Ambos UUIDs insertados sin duplicados" -ForegroundColor Green
    } else {
        Write-Host "`n❌ PRUEBA 4 FALLIDA: Se esperaban 2 registros, se encontraron $count" -ForegroundColor Red
    }
}

# =============================================
# PRUEBA 5: Double-click (mismo UUID simultáneo)
# =============================================
function Test-Prueba5-DoubleClick {
    Write-Host "`n========================================" -ForegroundColor Yellow
    Write-Host "PRUEBA 5: Double-Click - Mismo UUID" -ForegroundColor Yellow
    Write-Host "========================================`n" -ForegroundColor Yellow

    # Limpiar datos previos
    $cleanupQuery = "DELETE FROM gts_pp_Facturas WHERE UUID = 'TEST-UUID-DOUBLE'"
    sqlcmd -S $Server -U $Username -P $Password -d $Database -Q $cleanupQuery -h -1

    $queryDouble = @"
EXEC [dbo].[GTS_PRC_GuardarFactura]
    @UUID = 'TEST-UUID-DOUBLE',
    @RutaXml = 'C:\temp\double.xml',
    @RutaPdf = 'C:\temp\double.pdf',
    @NoOrdenes = '["4500003333"]',
    @JsonComparacion = '[]',
    @JsonComprobante = '{}',
    @DocumentoIdSAP = ''
"@

    # Ejecutar MISMO query 2 veces en paralelo (simula double-click)
    Write-Host "Simulando double-click (2 requests simultáneos del mismo UUID)..." -ForegroundColor Cyan
    $job1 = Invoke-SqlQueryParallel -Query $queryDouble -JobName "Click_1"
    $job2 = Invoke-SqlQueryParallel -Query $queryDouble -JobName "Click_2"

    # Esperar a que ambos terminen
    Write-Host "`nEsperando a que ambos clicks terminen...`n" -ForegroundColor Yellow
    $job1, $job2 | Wait-Job | Out-Null

    # Obtener resultados
    $result1 = Receive-Job -Name "Click_1"
    $result2 = Receive-Job -Name "Click_2"

    # Limpiar jobs
    Remove-Job -Name "Click_1", "Click_2"

    # Verificar resultados
    Write-Host "`n--- ANÁLISIS DE RESULTADOS ---" -ForegroundColor Yellow

    if ($result1.Success -and $result2.Success) {
        $timeDiff = [Math]::Abs(($result1.StartTime - $result2.StartTime).TotalMilliseconds)
        Write-Host "✅ Ambos clicks se ejecutaron" -ForegroundColor Green
        Write-Host "Diferencia de inicio: $timeDiff ms" -ForegroundColor Cyan

        # Verificar mensajes
        Write-Host "`nResultados:" -ForegroundColor Cyan
        Write-Host "Click 1: $($result1.Results | Select-Object -First 1 -ExpandProperty Message)" -ForegroundColor Gray
        Write-Host "Click 2: $($result2.Results | Select-Object -First 1 -ExpandProperty Message)" -ForegroundColor Gray
    }

    # Verificar en BD
    $verifyQuery = @"
SELECT UUID, FechaCompracion, DocumentoIdSAP
FROM gts_pp_Facturas
WHERE UUID = 'TEST-UUID-DOUBLE'
"@

    Write-Host "`n--- REGISTROS EN BD ---" -ForegroundColor Yellow
    sqlcmd -S $Server -U $Username -P $Password -d $Database -Q $verifyQuery -s "|"

    # Verificar que NO hay duplicados
    $countQuery = "SELECT COUNT(*) as Total FROM gts_pp_Facturas WHERE UUID = 'TEST-UUID-DOUBLE'"
    $count = sqlcmd -S $Server -U $Username -P $Password -d $Database -Q $countQuery -h -1

    if ($count -eq 1) {
        Write-Host "`n✅ PRUEBA 5 EXITOSA: Solo 1 registro (sin duplicado)" -ForegroundColor Green
        Write-Host "   Primer request hizo INSERT, segundo hizo UPDATE" -ForegroundColor Green
    } else {
        Write-Host "`n❌ PRUEBA 5 FALLIDA: Se esperaba 1 registro, se encontraron $count" -ForegroundColor Red
    }
}

# =============================================
# MENÚ PRINCIPAL
# =============================================
function Show-Menu {
    Write-Host "`n╔════════════════════════════════════════╗" -ForegroundColor Cyan
    Write-Host "║  PRUEBAS DE CONCURRENCIA - SQL SERVER  ║" -ForegroundColor Cyan
    Write-Host "╚════════════════════════════════════════╝" -ForegroundColor Cyan
    Write-Host "`n1. Prueba 4: Concurrencia (UUIDs diferentes)" -ForegroundColor White
    Write-Host "2. Prueba 5: Double-click (mismo UUID)" -ForegroundColor White
    Write-Host "3. Ejecutar AMBAS pruebas" -ForegroundColor White
    Write-Host "4. Salir" -ForegroundColor White
    Write-Host "`nSeleccione una opción: " -ForegroundColor Yellow -NoNewline
}

# Verificar que existe System.Data.SqlClient
Add-Type -AssemblyName System.Data

# Loop del menú
do {
    Show-Menu
    $opcion = Read-Host

    switch ($opcion) {
        "1" { Test-Prueba4-ConcurrenciaUUIDs }
        "2" { Test-Prueba5-DoubleClick }
        "3" {
            Test-Prueba4-ConcurrenciaUUIDs
            Test-Prueba5-DoubleClick
        }
        "4" {
            Write-Host "`nSaliendo..." -ForegroundColor Yellow
            break
        }
        default { Write-Host "`nOpción inválida" -ForegroundColor Red }
    }

    if ($opcion -ne "4") {
        Write-Host "`nPresione Enter para continuar..." -ForegroundColor Gray
        Read-Host
    }

} while ($opcion -ne "4")

Write-Host "`n✅ Script finalizado`n" -ForegroundColor Green
