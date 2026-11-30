# Uso de IA na Avaliação P2 – MauiAppTempoP2

Conforme o item I das instruções da prova, este arquivo registra os prompts usados com IA.

- **Ferramenta:** Claude Code (Anthropic), rodando no terminal dentro deste repositório.
- **Data:** 30/11/2026

## Prompt usado

```
Leia o arquivo "Avaliação P2 - Prog. Disp. Móveis II - 2026-2.pdf", que contém o enunciado da
avaliação P2. Este repositório contém os dois projetos desenvolvidos em aula e citados no enunciado:
- MauiAppTempoAgora: consumo do web service Open Weather (HttpClient + Newtonsoft.Json);
- MauiAppMinhasCompras: persistência de dados com SQLite (sqlite-net-pcl).

Crie um novo app .NET MAUI (.NET 10), em uma pasta própria na raiz do repositório, que atenda aos
5 requisitos do enunciado:
1. Consultar o web service da Open Weather e gravar no SQLite um histórico das consultas com todos
   os dados obtidos, sem gravar dados nulos.
2. Apresentar a previsão de forma customizada de acordo com o ícone recebido do web service
   (ex.: se estiver chovendo, mostrar o ícone e um visual de chuva).
3. Criar uma tela para buscar as consultas anteriores por cidade e por período
   (data e hora inicial e data e hora final).
4. A tela inicial deve ser uma ListView com as consultas realizadas, mostrando a data da consulta,
   a cidade, a temperatura e o tempo.
5. Na ListView, criar um menu de contexto que permita remover uma consulta do banco SQLite.

Regras:
- Siga ao máximo o padrão de código dos dois projetos de aula: mesmas pastas (Models, Services,
  Helpers, Views), mesmos nomes de classes e métodos (Tempo, DataService.GetTempo,
  SQLiteDatabaseHelper com Insert/Select/Delete/Search, App.Db), mesmos pacotes e o mesmo estilo
  de XAML (ListView com ViewCell e ContextActions, ToolbarItems, DisplayAlert).
- Se encontrar erros nos projetos de aula, corrija-os no novo app em vez de copiá-los.
- Não altere os projetos de aula existentes.
- Ao final, compile o app para Windows e Android e explique como testar cada um dos 5 requisitos.
```

## Prompts de ajustes

### Mudança das cores do design

```
altere as cores do design tire o roxo e o azul coloque um tom de verde que as letras fiquem visiveis
```

O que mudou:
- `Resources/Styles/Colors.xaml`: as cores roxas e azuis do modelo viraram tons de verde (verde principal `#2E7D32` nos botões).
- `Resources/Styles/Styles.xaml`: barra de cima verde com título e botões em branco.
- Cabeçalho das listas (`ListaConsultas.xaml` e `BuscarConsultas.xaml`) em verde claro com letras pretas.
- Ícone, tela de abertura e cores do Android em verde.
- `Views/NovaConsulta.xaml.cs` → `AplicarVisual`: as cores do cartão que eram azuis ou roxas viraram tons de verde
  (texto branco nos verdes escuros e preto nos claros). Sol continua amarelo e névoa continua cinza.

### Correção dos textos com acentos errados

```
verifique o projeto e corrija as palavras que não estão escritas corretamente exemplo: BotÃµes
```

O que mudou:
- Os acentos de `ListaConsultas.xaml` e `BuscarConsultas.xaml` tinham sido estragados pela troca de cores
  (o arquivo foi salvo com a codificação errada). Ex.: `HistÃ³rico` → Histórico, `AtÃ©` → Até, `Â°C` → °C.
- O restante do projeto foi conferido e não tinha outros erros.

## O que foi gerado e onde está cada requisito

| Requisito | Onde está |
|---|---|
| 1) Consulta ao Open Weather e histórico no SQLite sem nulos | `Services/DataService.cs` (consulta), `Models/Tempo.cs` (dados gravados), `Helpers/SQLiteDatabaseHelper.cs` → `Insert` recusa consulta com algum dado nulo |
| 2) Visual customizado pelo ícone | `Views/NovaConsulta.xaml.cs` → método `AplicarVisual` (cor, mensagem e ícone mudam conforme o código do ícone: sol, nuvens, chuva, tempestade, neve, névoa) |
| 3) Busca por cidade e período | `Views/BuscarConsultas.xaml(.cs)` + `SQLiteDatabaseHelper.Search` |
| 4) Tela inicial com ListView das consultas | `Views/ListaConsultas.xaml(.cs)` (data, cidade, temperatura e tempo), definida como tela inicial no `AppShell.xaml` |
| 5) Menu de contexto para remover | `ViewCell.ContextActions` com o `MenuItem` "Remover" em `ListaConsultas.xaml` (e também na tela de busca) |

Correções em relação aos projetos de aula:
- `App.Db` agora cria o banco (no MinhasCompras o `_db` nunca era criado e ficava nulo).
- No TempoAgora, `<Grid.Row="1">` no XAML era inválido e os eventos `async Task` não compilavam; aqui viraram `Grid` e `async void`.
- A busca usa parâmetros `?` no SQL em vez de juntar o texto direto na consulta.

## Como testar
1. Abrir `MauiAppTempoP2.slnx` no Visual Studio e rodar no Windows ou no emulador Android.
2. **Nova consulta** → digitar `Jau,BR` (ou `London`, `Tokyo`) → **Pesquisar**: aparece o cartão colorido conforme o tempo e a mensagem "Consulta salva no histórico".
3. Voltar: a consulta aparece na lista da tela inicial (tocar nela mostra todos os dados).
4. **Buscar**: filtrar por cidade e período.
5. Segurar a linha (Android) ou clicar com o botão direito (Windows) → **Remover**.

> Observação: no Android, se a pasta do projeto tiver acento no caminho (ex.: "Área de Trabalho"),
> a compilação dá o erro APT2265. Basta copiar o projeto para uma pasta sem acento (ex.: `C:\Projetos`).
