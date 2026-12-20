# PreToolUse hook: refuses any tool call that would change, delete or move an existing file in MyStore.Tests.
# New files may still be created there. Build output (bin, obj) is not protected.

$ErrorActionPreference = 'Stop'

$BlockExitCode = 2
$AllowExitCode = 0
$FileTools = @('Edit', 'Write', 'MultiEdit', 'NotebookEdit')
$ShellTools = @('Bash', 'PowerShell')
$ProtectedFilePattern = '(?i)[\\/]MyStore\.Tests[\\/](?!(bin|obj)[\\/])'
$ProtectedMentionPattern = '(?i)MyStore\.Tests(?![\\/](bin|obj)\b)'
$ModifyingCommandPattern = '(?i)((^|[\s;&|(])(rm|rmdir|del|erase|rd|ri|Remove-Item|mv|move|Move-Item|Rename-Item|ren|cp|copy|Copy-Item|Set-Content|Add-Content|Clear-Content|Out-File|truncate|sed\s+-i|git\s+(checkout|restore|rm|mv|reset|stash))\b)|(>{1,2}(?!\s*(&|\$null|/dev/null)))'

function Read-HookInput {
    $utf8Reader = New-Object System.IO.StreamReader([Console]::OpenStandardInput(), [System.Text.Encoding]::UTF8)
    return $utf8Reader.ReadToEnd() | ConvertFrom-Json
}

function Resolve-FullPath([string]$path, [string]$baseDirectory) {
    if ([System.IO.Path]::IsPathRooted($path)) {
        return [System.IO.Path]::GetFullPath($path)
    }
    return [System.IO.Path]::GetFullPath((Join-Path $baseDirectory $path))
}

function Test-ProtectedFile([string]$fullPath) {
    if ($fullPath -notmatch $ProtectedFilePattern) {
        return $false
    }
    return Test-Path -LiteralPath $fullPath -PathType Leaf
}

function Test-ModifyingShellCommand([string]$command) {
    if ($command -notmatch $ProtectedMentionPattern) {
        return $false
    }
    return $command -match $ModifyingCommandPattern
}

function Stop-ToolCall([string]$target) {
    [Console]::OutputEncoding = [System.Text.Encoding]::UTF8
    [Console]::Error.WriteLine("Existing tests in MyStore.Tests are protected and must not be changed, deleted or moved: $target. Add new tests in a new file instead.")
    exit $BlockExitCode
}

$hookInput = Read-HookInput
$toolName = $hookInput.tool_name
$toolInput = $hookInput.tool_input

if ($FileTools -contains $toolName) {
    $targetPath = if ($toolInput.file_path) { $toolInput.file_path } else { $toolInput.notebook_path }
    if (-not $targetPath) {
        exit $AllowExitCode
    }
    $fullPath = Resolve-FullPath $targetPath $hookInput.cwd
    if (Test-ProtectedFile $fullPath) {
        Stop-ToolCall $fullPath
    }
}

if ($ShellTools -contains $toolName) {
    if (Test-ModifyingShellCommand $toolInput.command) {
        Stop-ToolCall $toolInput.command
    }
}

exit $AllowExitCode
