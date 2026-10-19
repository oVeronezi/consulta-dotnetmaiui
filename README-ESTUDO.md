# Guia de Estudo — .NET MAUI (Prog. Dispositivos Móveis II)

Resumo do que está nos 4 projetos do repositório, no padrão usado pelo professor.
Cada seção aponta onde o conceito aparece no código.

| Projeto | Foco principal |
|---|---|
| `MauiAppMeuCombustivel` | `Entry`, `Button`, `Clicked`, `DisplayAlertAsync`, `if/else` |
| `MauiJogoDaVelha` | `Grid`, `Style` implícito, um handler para vários botões, `sender` |
| `MauiAppLogin` | `Models` com validação, `SecureStorage`, troca da tela raiz |
| `MauiAppHotel` | O mais completo: Models com regra de negócio, `Picker`, `Stepper`, `DatePicker`, binding, navegação, cadastro, login |

---

## 1. Estrutura de um projeto MAUI

```
MauiApp/
├── MauiApp.csproj        -> TargetFrameworks (net10.0-android, ios, windows...), UseMaui, fontes e imagens
├── MauiProgram.cs        -> ponto de entrada: registra o App e as fontes
├── App.xaml / App.xaml.cs -> recursos globais e criação da janela
├── AppShell.xaml         -> define a tela inicial (ShellContent)
├── Models/               -> classes de dados e regras de negócio
├── Views/                -> páginas (ContentPage) com .xaml + .xaml.cs
└── Resources/
    ├── Fonts/            -> .ttf (registradas no MauiProgram)
    ├── Images/           -> imagens
    └── Styles/           -> Colors.xaml e Styles.xaml
```

**Cada tela é um par de arquivos:** `.xaml` (visual) + `.xaml.cs` (código por trás / *code-behind*).
O vínculo é o `x:Class="MauiAppHotel.Views.Login"` no XAML e `public partial class Login : ContentPage` no C#.

### MauiProgram.cs — registrar fontes
```csharp
var builder = MauiApp.CreateBuilder();
builder
    .UseMauiApp<App>()
    .ConfigureFonts(fonts =>
    {
        fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
        fonts.AddFont("MozillaText-Regular.ttf", "MozillaText"); // apelido usado no FontFamily
        fonts.AddFont("MeaCulpa-Regular.ttf", "MeaCulpa");
    });
```
Uso no XAML: `FontFamily="MeaCulpa"`. O arquivo `.ttf` precisa estar em `Resources/Fonts` (o `.csproj` já inclui `Resources\Fonts\*`).

### App.xaml.cs — tamanho da janela (desktop)
```csharp
protected override Window CreateWindow(IActivationState? activationState)
{
    var w = new Window(new AppShell());
    w.Height = 700;
    w.Width = 400;
    return w;
}
```

### AppShell.xaml — tela inicial
```xml
<Shell ... xmlns:Views="clr-namespace:MauiAppHotel.Views"
       Shell.NavBarIsVisible="False">
    <ShellContent Title="Home"
                  ContentTemplate="{DataTemplate Views:Contratacao}"
                  Route="MainPage" />
</Shell>
```
- `xmlns:Views="clr-namespace:..."` permite referenciar as páginas da pasta `Views`.
- `Shell.NavBarIsVisible="False"` esconde a barra de título do Shell.
- Trocar a tela inicial do app = trocar a página no `ContentTemplate`.

---

## 2. Controles básicos (MeuCombustivel)

```xml
<Label Text="Preço do Etanol:"/>
<Entry x:Name="text_etanol"/>
<Button x:Name="button_enviar" Text="Calcular" Clicked="button_enviar_Clicked"/>
```
- `x:Name` dá nome ao controle para usá-lo no C# (`text_etanol.Text`).
- `Clicked="..."` liga o botão ao método do code-behind.
- Todo o conteúdo fica dentro de `ScrollView` > `VerticalStackLayout` (empilha na vertical; `Spacing`, `Padding`).

```csharp
private void button_enviar_Clicked(object sender, EventArgs e)
{
    double etanol = Convert.ToDouble(text_etanol.Text);
    double gasolina = Convert.ToDouble(text_gasolina.Text);
    string msg;

    if ((gasolina * 0.7) > etanol)      // regra dos 70%
        msg = "Compensa a GASOLINA";
    else
        msg = "Compensa o ETANOL";

    DisplayAlertAsync("Resultado", msg, "OK");
}
```
- Regra dos 70%: o etanol compensa quando seu preço é menor que 70% do preço da gasolina (`gasolina * 0.7 > etanol`). **Atenção**: no código do repositório as mensagens estão trocadas (esse caso mostra "Compensa a GASOLINA"). Confira com o professor qual lógica ele quer.
- `Convert.ToDouble(string)` converte o texto digitado. Se o campo vier vazio ou inválido, lança exceção → por isso nos outros projetos se usa `try/catch`.

### Alertas
```csharp
DisplayAlertAsync("Título", "Mensagem", "OK");                         // só informação
bool r = await DisplayAlertAsync("Sair", "Deseja sair?", "Sim", "Não"); // confirmação (retorna bool)
```
Quando usa o retorno, o método precisa ser `async` e o alerta usa `await`.

---

## 3. Layout com Grid e Estilos (JogoDaVelha)

```xml
<Grid RowDefinitions="*, *, *, *" ColumnDefinitions="*, *, *"
      Margin="10" RowSpacing="10" ColumnSpacing="10">
    <Label Text="Jogo da Velha" Grid.Row="0" Grid.Column="0" Grid.ColumnSpan="3"/>
    <Button x:Name="btn10" Grid.Row="1" Grid.Column="0" Clicked="Button_Clicked"/>
    ...
</Grid>
```
- `*` = divide o espaço igualmente; `Auto` = tamanho do conteúdo.
- `Grid.Row`/`Grid.Column` posicionam; `Grid.ColumnSpan="3"` ocupa 3 colunas. Índices começam em **0**.

### Style implícito (vale para todos os `Button` da página)
```xml
<ContentPage.Resources>
    <Style TargetType="Button">
        <Setter Property="BackgroundColor" Value="Transparent"/>
        <Setter Property="CornerRadius" Value="15"/>
        <Setter Property="TextColor" Value="White"/>
        <Setter Property="FontSize" Value="80"/>
        <Setter Property="BorderWidth" Value="1"/>
        <Setter Property="BorderColor" Value="White"/>
    </Style>
</ContentPage.Resources>
```
Sem `x:Key`, o estilo se aplica a **todos** os controles do tipo `TargetType` na página.

### Fundo degradê
```xml
<ContentPage.Background>
    <LinearGradientBrush>
        <GradientStop Color="Purple" Offset="0.3"/>
        <GradientStop Color="Red" Offset="1.0"/>
    </LinearGradientBrush>
</ContentPage.Background>
```

### Um único handler para vários botões
```csharp
private void Button_Clicked(object sender, EventArgs e)
{
    Button botao_pressionado = (Button)sender;   // quem disparou o evento
    botao_pressionado.IsEnabled = false;         // não deixa clicar de novo
    jogadas++;

    if (vez == "X") { botao_pressionado.Text = "X"; vez = "O"; }
    else            { botao_pressionado.Text = "O"; vez = "X"; }
    ...
}
```
- `sender` = o controle que chamou o evento; o cast `(Button)sender` descobre qual foi.
- Vitória = comparar `.Text` de 3 botões (linhas, colunas e 2 diagonais) para "X" e para "O".
- Empate: `jogadas == 9`.
- `zerar()` limpa os textos, reabilita os botões, `vez = "X"` e `jogadas = 0`.
- `return` após cada vitória evita checar as outras condições.

---

## 4. Models com validação (Login / Hotel)

Padrão do professor: **campo privado + propriedade com `get`/`set`**, lançando `Exception` se o valor for inválido.

```csharp
public class Usuario
{
    string? nome, email, senha;                 // campos privados

    public string? Nome
    {
        get => nome;
        set
        {
            if (string.IsNullOrEmpty(value?.ToString().Trim()))
                throw new Exception("Informe o nome");
            nome = value;
        }
    }
    // Email e Senha seguem o mesmo molde
}
```
- A validação acontece **no momento em que a propriedade é atribuída**.
- A tela captura com `try/catch` e mostra `ex.Message` no alerta (seção 8).
- `string?` = aceita nulo (nullable reference types).

### Model com regra de negócio (Hospedagem)
```csharp
public class Hospedagem
{
    Quarto _quarto_selecionado;
    public Quarto QuartoSelecionado
    {
        get => _quarto_selecionado;
        set
        {
            if (value == null) throw new Exception("... selecionar um quarto");
            _quarto_selecionado = value;
        }
    }

    int _qnt_adultos;
    public int QntAdultos
    {
        get => _qnt_adultos;
        set { if (value <= 0) throw new Exception("..."); _qnt_adultos = value; }
    }

    public int QntCriancas { get; set; }        // propriedade automática, sem validação

    DateTime? _data_checkin;   // DateTime? = nullable
    public DateTime? DataCheckin { get => _data_checkin; set { if (value == null) throw ...; _data_checkin = value; } }
    // DataCheckout idêntico

    // Propriedades SÓ de leitura (calculadas)
    public int Estadia => DataCheckout.Value.Subtract(DataCheckin.Value).Days;

    public double ValorTotal
    {
        get
        {
            double valor_adultos  = QntAdultos   * QuartoSelecionado.ValorDiariaAdulto;
            double valor_criancas = QntCriancas  * QuartoSelecionado.ValorDiariaCrianca;
            return (valor_adultos + valor_criancas) * Estadia;
        }
    }
}
```
- `DateTime.Subtract(...).Days` = diferença de dias entre duas datas.
- Propriedade calculada = só `get`, sem campo privado.
- `Quarto` é um Model simples: `Descricao`, `ValorDiariaAdulto`, `ValorDiariaCrianca` (propriedades automáticas).

---

## 5. Lista de dados em memória

```csharp
// App.xaml.cs — lista estática, acessível de qualquer tela via App.arr_usuarios
public static List<Usuario> arr_usuarios = new()
{
    new Usuario { Nome = "Leonardo", Email = "leo@email.com", Senha = "123" },
};
```
- `static` na classe `App` = compartilhada pelo app inteiro (enquanto ele estiver aberto; **some ao fechar**).
- Procurar com LINQ:
```csharp
bool encontrou = App.arr_usuarios.Any(i =>
    i.Email?.Trim().ToLower() == dados_digitados.Email?.Trim().ToLower() &&
    i.Senha == dados_digitados.Senha);

bool jaExiste = App.arr_usuarios.Any(u => u.Email?.ToLower() == txt_email.Text.Trim().ToLower());
```
- `Any(...)` retorna `bool`. `?.` evita erro com nulo. `.ToLower()` ignora maiúsculas/minúsculas.
- Adicionar: `App.arr_usuarios.Add(novoUsuario);`

---

## 6. Persistência com SecureStorage (Login)

Guarda pares chave/valor de forma segura no dispositivo; **sobrevive ao fechar o app**.

```csharp
await SecureStorage.SetAsync("usuario_logado", dados_digitados.Email);   // gravar
string? usuarioLogado = await SecureStorage.GetAsync("usuario_logado");  // ler (null se não existe)
SecureStorage.Remove("usuario_logado");                                  // apagar (logout)
```
- Padrão do professor: a **existência** da chave `usuario_logado` = usuário logado.
- Tudo `async`/`await` (exceto `Remove`).
- Variante usada no MauiAppLogin: `SecureStorage.Default.GetAsync(...)`, equivalente.

### Trocar a tela raiz (MauiAppLogin)
```csharp
App.Current.MainPage = new Protegida();   // vai para a área protegida
App.Current.MainPage = new Login();       // volta ao login (logout)
```
Troca a página raiz inteira (sem botão voltar). Já no Hotel o fluxo usa navegação em pilha (seção 7).

### Verificar login ao abrir a tela — `OnAppearing`
```csharp
protected override async void OnAppearing()
{
    base.OnAppearing();
    string? usuarioLogado = await SecureStorage.GetAsync("usuario_logado");
    btn_entrar_sair.Text = !string.IsNullOrEmpty(usuarioLogado) ? "Sair" : "Entrar";
}
```
- `OnAppearing` roda **toda vez** que a tela aparece (inclusive ao voltar de outra). O construtor roda só uma vez.
- Operador ternário `condição ? valorSe : valorSenão`.

### Fluxo do Hotel (botão Entrar/Sair)
1. Se há `usuario_logado` → pergunta se quer sair → `Remove` e troca o texto para "Entrar".
2. Se não há → `Navigation.PushAsync(new Login())`.
3. Em "Finalizar pedido" (`HospedagemContratada`): sem login → alerta e vai para o `Login`; com login → mensagem de sucesso com o nome.

---

## 7. Navegação entre telas (Hotel)

```csharp
await Navigation.PushAsync(new Login());      // abre uma tela por cima (pilha)
await Navigation.PopAsync();                  // fecha a tela atual e volta
```
Passando dados de uma tela para outra via `BindingContext`:
```csharp
Hospedagem h = new() { QntAdultos = ..., QuartoSelecionado = ..., DataCheckin = ..., DataCheckout = ... };

Navigation.PushAsync(new HospedagemContratada()
{
    BindingContext = h        // a tela destino enxerga o objeto h no {Binding}
});
```
- A navegação `PushAsync` só funciona dentro de um `NavigationPage`/Shell.
- Inicializador de objeto `new X() { Prop = valor }` é usado em todo o projeto.

---

## 8. Tratamento de erros — `try/catch`

```csharp
try
{
    Usuario dados_digitados = new()
    {
        Email = txt_email.Text,    // o set lança Exception se vazio
        Senha = txt_senha.Text
    };
    ...
}
catch (Exception ex)
{
    await DisplayAlertAsync("Ops", ex.Message, "OK");   // mostra a mensagem do throw
}
```
- Fecha o ciclo: **Model valida (throw) → tela captura (catch) → alerta mostra `ex.Message`**.
- Validações extras na tela (Cadastro): `string.IsNullOrWhiteSpace(txt_nome.Text)` + `return;` após o alerta.
- Confirmar senha: `if (txt_senha.Text != txt_confirma_senha.Text)`.

---

## 9. Controles da tela de Contratação (Hotel)

### Stepper (botões + e −)
```xml
<Stepper x:Name="stp_adultos" Minimum="0" Maximum="10" Increment="1"/>
```
Valor no C#: `stp_adultos.Value` (é `double`) → `Convert.ToInt16(stp_adultos.Value)`.

### Mostrar o valor do Stepper em um Label (binding entre controles)
```xml
<Label Text="{Binding Value}" BindingContext="{x:Reference stp_adultos}"/>
```
`x:Reference` aponta para outro controle pelo `x:Name`; o Label atualiza sozinho.

### Picker (lista de opções) com objetos
```xml
<Picker x:Name="pck_quarto" Title="Escolha sua acomodação"
        ItemDisplayBinding="{Binding Descricao}"/>
```
```csharp
ObservableCollection<Quarto> lista_quartos = new() { new Quarto() { Descricao = "Suite Master", ValorDiariaAdulto = 200, ValorDiariaCrianca = 100 }, ... };

pck_quarto.ItemsSource = lista_quartos;            // no construtor, após InitializeComponent()
QuartoSelecionado = (Quarto)pck_quarto.SelectedItem   // cast para pegar o objeto escolhido
```
- `ItemDisplayBinding` define qual propriedade do objeto aparece na lista.
- `SelectedItem` é `null` se nada foi escolhido → o Model lança "selecione um quarto".
- `ObservableCollection<T>` (`using System.Collections.ObjectModel;`) avisa a tela quando a lista muda.

### DatePicker (datas)
```xml
<DatePicker x:Name="dtpck_checkin" DateSelected="dtpck_checkin_DateSelected"/>
<DatePicker x:Name="dtpck_checkout"/>
```
```csharp
dtpck_checkin.MinimumDate  = DateTime.Now;               // não permite data passada
dtpck_checkout.MinimumDate = DateTime.Now.AddDays(1);    // mínimo: amanhã

private void dtpck_checkin_DateSelected(object sender, DateChangedEventArgs e)
{
    dtpck_checkout.MinimumDate = e.NewDate?.AddDays(1);   // checkout sempre depois do checkin
}
```
Valor: `dtpck_checkin.Date`. Evento `DateSelected` traz `e.NewDate` e `e.OldDate`.

---

## 10. Data Binding na tela de resultado (HospedagemContratada)

O `BindingContext` (o objeto `Hospedagem` enviado) alimenta os Labels:
```xml
<Label Text="{Binding QuartoSelecionado.Descricao}"/>
<Label Text="{Binding QntAdultos}"/>
<Label Text="{Binding DataCheckin, StringFormat='{}{0:dd/MM/yyyy}'}"/>
<Label Text="{Binding Estadia}"/>
<Label Text="{Binding ValorTotal, StringFormat='{}{0:c}'}"/>
```
- `{Binding Propriedade}` lê do objeto do `BindingContext`; aceita caminho aninhado (`QuartoSelecionado.Descricao`).
- `StringFormat='{}{0:dd/MM/yyyy}'` formata data; `{0:c}` formata como **moeda**. O `{}` no início é obrigatório (escape do XAML).
- Esta tela nem precisa de código para preencher os campos; o `.xaml.cs` só tem o botão "Finalizar".

---

## 11. Visual e recursos (Hotel)

### Cores e estilos globais — `Resources/Styles/Colors.xaml`
```xml
BackgroundColor="{StaticResource Gray100}"
TextColor="{StaticResource Primary}"
```
Cores disponíveis: `Primary` (#512BD4), `PrimaryDark`, `Gray100`…`Gray950`.
`{StaticResource Chave}` busca no dicionário de recursos.

### Border com cantos arredondados (cartões)
```xml
<Border Padding="10" StrokeShape="RoundRectangle 10" Background="{StaticResource Gray600}">
    ...
</Border>
```

### Estilo local de Label
```xml
<ContentPage.Resources>
    <Style TargetType="Label">
        <Setter Property="TextColor" Value="{StaticResource Gray200}"/>
        <Setter Property="VerticalTextAlignment" Value="Center"/>
        <Setter Property="HorizontalTextAlignment" Value="Center"/>
    </Style>
</ContentPage.Resources>
```

### Propriedades de texto/espaçamento úteis
| Propriedade | Exemplo |
|---|---|
| Tamanho | `FontSize="60"` ou nomeado: `Title`, `Subtitle`, `Large` |
| Fonte | `FontFamily="MeaCulpa"` |
| Alinhamento do texto | `HorizontalTextAlignment="Center"` |
| Caixa alta | `TextTransform="Uppercase"` |
| Margem externa | `Margin="0, 30, 0, 30"` (esq, topo, dir, base) |
| Margem simétrica | `Margin="300, 20"` (horizontal, vertical) |
| Espaço interno | `Padding="10"` |
| Espaço entre filhos | `Spacing="10"` (stack) |
| Botão "link" | `BackgroundColor="Transparent" TextColor="{StaticResource Primary}"` |

### Campos de entrada
```xml
<Entry x:Name="txt_email" Keyboard="Email" Placeholder="seu@email.com"/>
<Entry x:Name="txt_senha" IsPassword="True" Placeholder="Digite sua senha"/>
```
- `Keyboard="Email"` abre o teclado de e-mail; `Placeholder` = texto de dica.
- `IsPassword="True"` **esconde** os caracteres.

---

## 12. Convenções de nome do professor

| Elemento | Padrão | Exemplo |
|---|---|---|
| Controles | prefixo + `_` + nome | `txt_email`, `btn_entrar_sair`, `lbl_boasvindas`, `stp_adultos`, `pck_quarto`, `dtpck_checkin` |
| Campos privados | `_snake_case` ou minúsculo | `_qnt_adultos`, `nome` |
| Propriedades | PascalCase | `QntAdultos`, `ValorTotal` |
| Listas | prefixo `arr_`/`lista_` | `arr_usuarios`, `lista_quartos` |
| Handlers | `Button_Clicked`, `Button_Voltar_Clicked` | |
| Comentários | em português, explicando a intenção | `// se o valor for nulo, dispara a exception` |

---

## 13. Armadilhas / pontos de atenção encontrados no código

- **MeuCombustivel**: as mensagens do resultado estão invertidas em relação à regra dos 70% (ver seção 2); `Convert.ToDouble` com campo vazio **quebra** sem `try/catch`.
- **Hotel, Contratacao.xaml**: o `DatePicker` do check-out usa `Grid.Column="2"`, mas o Grid só tem 2 colunas (0 e 1). Funciona por acaso; o correto seria `Grid.Column="1"`.
- **Hotel, Login.xaml**: usa `Keyboard="Password"` (isso **não** esconde a senha). Para esconder, use `IsPassword="True"` como no Cadastro.
- **Hospedagem.Estadia** usa `.Value` direto; se alguma data for nula dá exceção, por isso o `try/catch` ao montar o objeto.
- **Login/Protegida (MauiAppLogin)**: `Task.Run` altera `lbl_boasvindas.Text` fora da thread da UI; no Hotel isso foi corrigido usando `OnAppearing` + `await`. Prefira a versão do Hotel.
- `App.Current.MainPage` está marcado como obsoleto nas versões novas do MAUI (gera aviso), mas é o que o professor usa.
- `Navigation.PushAsync` sem `await` (como em `Contratacao.Button_Clicked`) funciona, mas o ideal é `await` num método `async`.
- Na entrega: apagar as pastas **`bin`** e **`obj`** antes de gerar o `.zip` e nomear o arquivo conforme a prova pedir.

---

## 14. Checklist de receitas (o que provavelmente cai)

1. **Criar um Model** com validação por `throw new Exception(...)` nos setters.
2. **Tela de cadastro** (várias `Entry` + validações + confirmar senha + `Add` na lista).
3. **Tela de login** (busca com `Any` + `SecureStorage.SetAsync`).
4. **Login persistente** (`OnAppearing` + `GetAsync`; botão Entrar/Sair com `Remove`).
5. **Navegação** (`PushAsync`, `PopAsync`, `BindingContext` para passar objeto).
6. **Cálculo com regra de negócio** na propriedade do Model (descontos, acréscimos, total).
7. **Picker / Stepper / DatePicker** e leitura dos valores.
8. **Exibir resultado** com `Binding` e `StringFormat` (`{0:c}`, `{0:dd/MM/yyyy}`).
9. **Visual**: `Border`, `Grid`, estilos, cores `StaticResource`, fontes, degradê.
10. **Comentar tudo** em português, como o professor.
