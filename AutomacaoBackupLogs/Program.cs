using System;
using System.IO;
using System.Collections.Generic;

namespace AutomacaoBackupLogs
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA AVANÇADO DE RETENÇÃO DE BACKUPS ===");

            int diasLimite = 0;
            bool modoAvancado = false;

            if (!ObterRegraRetencao(out diasLimite, out modoAvancado))
            {
                Console.WriteLine("Opção inválida. Encerrando o sistema.");
                return;
            }

            Console.WriteLine("\nDigite o caminho completo da pasta de backups:");
            string caminhoPasta = Console.ReadLine();

            if (!Directory.Exists(caminhoPasta))
            {
                Console.WriteLine("Erro: O diretório especificado não foi encontrado no sistema.");
                return;
            }

            DateTime dataAtual = DateTime.Now;
            List<string> logsAuditoria = InicializarLog(dataAtual, caminhoPasta);
            List<string> arquivosParaExcluir = new List<string>();
            long totalBytesExcluidos = 0;

            Console.WriteLine("\nIniciando análise do diretório (Modo Simulação)...\n");

            // Chama o método que faz a varredura da pasta
            AnalisarDiretorio(caminhoPasta, dataAtual, diasLimite, modoAvancado, logsAuditoria, arquivosParaExcluir, ref totalBytesExcluidos);

            // Chama o método que exibe os Gigabytes
            ExibirResumo(arquivosParaExcluir.Count, totalBytesExcluidos);

            if (arquivosParaExcluir.Count > 0)
            {
                ConfirmarEExecutarExclusao(arquivosParaExcluir, logsAuditoria);
            }
            else
            {
                Console.WriteLine("Nenhum arquivo atende aos critérios de exclusão.");
            }

            SalvarLogAuditoria(caminhoPasta, dataAtual, logsAuditoria);

            Console.WriteLine("\nPressione Enter para fechar.");
            Console.ReadLine();
        }

        static bool ObterRegraRetencao(out int diasLimite, out bool modoAvancado)
        {
            diasLimite = 0;
            modoAvancado = false;

            Console.WriteLine("\nEscolha a regra de retenção para os backups:");
            Console.WriteLine("1 - 3 dias (Margem segura para backup diário)");
            Console.WriteLine("2 - 9 dias (Margem segura para backup semanal)");
            Console.WriteLine("3 - 17 dias (Margem segura para backup quinzenal)");
            Console.WriteLine("4 - 32 dias (Margem segura para backup mensal)");
            Console.WriteLine("5 - Avançado (Mantém últimos 90 dias totais; anteriores apenas os dias 1 e 16)");
            Console.Write("Opção: ");

            string opcao = Console.ReadLine();

            if (opcao == "1") diasLimite = 3;
            else if (opcao == "2") diasLimite = 9;
            else if (opcao == "3") diasLimite = 17;
            else if (opcao == "4") diasLimite = 32;
            else if (opcao == "5") modoAvancado = true;
            else return false;

            return true;
        }

        static List<string> InicializarLog(DateTime dataAtual, string caminhoPasta)
        {
            return new List<string>
            {
                "=== RELATÓRIO DE AUDITORIA DE BACKUPS ===",
                $"Data da Execução: {dataAtual}",
                $"Diretório: {caminhoPasta}\n"
            };
        }

        static void AnalisarDiretorio(string caminhoPasta, DateTime dataAtual, int diasLimite, bool modoAvancado, List<string> logsAuditoria, List<string> arquivosParaExcluir, ref long totalBytesExcluidos)
        {
            string[] arquivos = Directory.GetFiles(caminhoPasta);

            foreach (string arquivo in arquivos)
            {
                if (!EhArquivoDeBackup(arquivo)) continue;

                DateTime dataModificacao = File.GetLastWriteTime(arquivo);
                int diasDeIdade = (int)(dataAtual - dataModificacao).TotalDays;

                bool deveExcluir = false;
                string motivo = "";

                // Delega a decisão de excluir para outro método
                AvaliarRetencao(diasDeIdade, dataModificacao, diasLimite, modoAvancado, out deveExcluir, out motivo);

                RegistrarAnaliseArquivo(arquivo, dataModificacao, deveExcluir, motivo, logsAuditoria, arquivosParaExcluir, ref totalBytesExcluidos);
            }
        }

        static bool EhArquivoDeBackup(string arquivo)
        {
            return arquivo.EndsWith(".bak", StringComparison.OrdinalIgnoreCase) ||
                   arquivo.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) ||
                   arquivo.EndsWith(".dom", StringComparison.OrdinalIgnoreCase);
        }

        // Método focado EXCLUSIVAMENTE nas regras matemáticas (Dias 1 e 16, etc.)
        static void AvaliarRetencao(int diasDeIdade, DateTime dataModificacao, int diasLimite, bool modoAvancado, out bool deveExcluir, out string motivo)
        {
            if (modoAvancado)
            {
                if (diasDeIdade <= 90)
                {
                    deveExcluir = false;
                    motivo = "Mantido: Dentro do período recente de 90 dias.";
                }
                else if (dataModificacao.Day == 1 || dataModificacao.Day == 16)
                {
                    deveExcluir = false;
                    motivo = $"Mantido: Cópia histórica do dia {dataModificacao.Day} do mês.";
                }
                else
                {
                    deveExcluir = true;
                    motivo = $"Excluído: Fora da política de retenção histórica (Modificado no dia {dataModificacao.Day}).";
                }
            }
            else
            {
                if (diasDeIdade >= diasLimite)
                {
                    deveExcluir = true;
                    motivo = $"Excluído: Ultrapassou a retenção de {diasLimite} dias.";
                }
                else
                {
                    deveExcluir = false;
                    motivo = $"Mantido: Dentro da retenção de {diasLimite} dias.";
                }
            }
        }

        static void RegistrarAnaliseArquivo(string arquivo, DateTime dataModificacao, bool deveExcluir, string motivo, List<string> logsAuditoria, List<string> arquivosParaExcluir, ref long totalBytesExcluidos)
        {
            if (deveExcluir)
            {
                FileInfo infoArquivo = new FileInfo(arquivo);
                totalBytesExcluidos += infoArquivo.Length;
                arquivosParaExcluir.Add(arquivo);

                string logLine = $"[ALVO DE EXCLUSÃO] {Path.GetFileName(arquivo)} (Modificado: {dataModificacao:dd/MM/yyyy}) -> {motivo}";
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(logLine);
                logsAuditoria.Add(logLine);
            }
            else
            {
                string logLine = $"[MANTER] {Path.GetFileName(arquivo)} (Modificado: {dataModificacao:dd/MM/yyyy}) -> {motivo}";
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(logLine);
                logsAuditoria.Add(logLine);
            }
            Console.ResetColor();
        }

        static void ExibirResumo(int totalArquivos, long totalBytes)
        {
            double totalGB = totalBytes / (1024.0 * 1024.0 * 1024.0);
            Console.WriteLine("\n--------------------------------------------------");
            Console.WriteLine("RESUMO DA ANÁLISE:");
            Console.WriteLine($"Total de arquivos marcados para exclusão: {totalArquivos}");
            Console.WriteLine($"Espaço total a ser liberado: {totalGB:F2} GB");
            Console.WriteLine("--------------------------------------------------\n");
        }

        // Método focado exclusivamente no bloco Try-Catch de deleção e interação final
        static void ConfirmarEExecutarExclusao(List<string> arquivosParaExcluir, List<string> logsAuditoria)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Deseja executar a EXCLUSÃO FÍSICA destes arquivos agora? (S/N): ");
            Console.ResetColor();

            string confirmacao = Console.ReadLine();

            if (confirmacao.Equals("S", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("\nIniciando exclusão...");
                logsAuditoria.Add("\n=== RESULTADO DA EXCLUSÃO FÍSICA ===");

                int excluidosComSucesso = 0;
                int erros = 0;

                foreach (string arquivo in arquivosParaExcluir)
                {
                    try
                    {
                        File.Delete(arquivo); 
                        Console.WriteLine($"[APAGADO] {Path.GetFileName(arquivo)}");
                        logsAuditoria.Add($"[SUCESSO] Arquivo apagado: {Path.GetFileName(arquivo)}");
                        excluidosComSucesso++;
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine($"[ERRO] Falha ao apagar {Path.GetFileName(arquivo)}: {ex.Message}");
                        Console.ResetColor();
                        logsAuditoria.Add($"[ERRO] Falha ao apagar {Path.GetFileName(arquivo)}: {ex.Message}");
                        erros++;
                    }
                }
                Console.WriteLine($"\nProcesso concluído: {excluidosComSucesso} apagados, {erros} erros.");
            }
            else
            {
                Console.WriteLine("\nExclusão cancelada pelo usuário. Os arquivos foram mantidos.");
                logsAuditoria.Add("\n[AÇÃO] Exclusão cancelada pelo usuário na etapa de confirmação.");
            }
        }

        // Método focado apenas em escrever dados no disco rígido
        static void SalvarLogAuditoria(string caminhoPasta, DateTime dataAtual, List<string> logsAuditoria)
        {
            try
            {
                string subpastaLogs = Path.Combine(caminhoPasta, "Logs");

                if (!Directory.Exists(subpastaLogs))
                {
                    Directory.CreateDirectory(subpastaLogs);
                }

                string nomeArquivoLog = $"Log_Limpeza_{dataAtual:yyyyMMdd_HHmmss}.txt";
                string caminhoLog = Path.Combine(subpastaLogs, nomeArquivoLog);

                File.WriteAllLines(caminhoLog, logsAuditoria);

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\n[AUDITORIA] Relatório de log salvo em: {caminhoLog}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[AVISO] Não foi possível salvar o arquivo de log: {ex.Message}");
            }
        }
    }
}