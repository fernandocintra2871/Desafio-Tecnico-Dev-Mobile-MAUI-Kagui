# 📱 MauiAndroidApp - Desafio Técnico Kogui Mobile

Este projeto foi desenvolvido como parte do **Desafio Técnico – Dev Mobile (MAUI) – Kogui**.  
O objetivo foi criar uma aplicação **.NET MAUI (Android)** utilizando **.NET 8**, consumindo a [The Color API](https://www.thecolorapi.com/) e exibindo informações em diferentes seções.



## 🎯 Objetivos do Desafio 
1. **Definir uma classe e instanciar uma lista de itens** 
- Criar uma classe base de acordo com o diagrama fornecido no enunciado. 
    - **Classe ChaveCor**
        - COR
        - COMPONENTE
        - HEX
- Instanciar objetos dessa classe com os valores pré-definidos. 
- Exibir, na primeira seção da aplicação, a listagem completa desses itens. 

2. **Consumir a The Color API e exibir as cores** 
- Utilizar a [The Color API](https://www.thecolorapi.com/) para buscar informações de uma lista de cores definidas em hexadecimal. 
- Para cada cor, exibir: 
    - O **nome da cor** obtido pela API 
    - O **código hexadecimal** 
- Formar e exibir uma **frase final** utilizando os dados retornados pela API junto com os componentes definidos na solução. 
- Mostrar tudo em formato de **Cards** na segunda seção da aplicação. 

3. **Exibir uma ASCII Art gerada a partir de uma matriz** 
- Utilizar a matriz fornecida no desafio como entrada. 
- Renderizar a saída como uma **figura em ASCII (ASCII Art)** junto com o **nome do objeto** reconhecido. 
- Essa exibição deve ser apresentada na terceira seção da aplicação.


## 🗂️ Estrutura do Projeto
O projeto está organizado da seguinte forma:

```text
MAUIANDROIDAPP/
│
├── Resources/
│   ├── Images/          # Recursos de imagens
│   ├── Raw/             # Arquivos de apoio (ex.: matriz.txt)
│   ├── Splash/          # Configuração da Splash Screen
│   └── Styles/          # Definições de estilo (Colors.xaml, Styles.xaml)
│
├── Services/            # Camada de serviços (consumo da API)
├── ViewModels/          # Camada de ViewModels (MVVM)
├── Views/               # Telas (Pages) da aplicação
│
├── App.xaml             # Configuração principal da aplicação
├── AppShell.xaml        # Definição de rotas e navegação
├── MauiProgram.cs       # Configuração inicial do MAUI
└── MauiAndroidApp.sln   # Solução do projeto
```


## ⚙️ Tecnologias Utilizadas
- **.NET 8**
- **.NET MAUI (Android)**
- **MVVM Pattern**
- **The Color API**

## 🖼️ Telas

<p align="center">
  <img src="images/menu.png" alt="Menu" width="200"/>
  <br>
  <em>Menu</em>
</p>

<p align="center">
  <img src="images/secao1.png" alt="secao1" width="200"/>
  <br>
  <em>Seção 1 - Lista de objetos instanciados</em>
</p>

<p align="center">
  <img src="images/secao2.png" alt="secao2" width="200"/>
  <br>
  <em>Seção 2 - Cards e a Frase</em>
</p>

<p align="center">
  <img src="images/secao3.png" alt="secao3" width="200"/>
  <br>
  <em>Seção 3 - ASCII art da matriz</em>
</p>



## ▶️ Como Rodar o Projeto
1. Clone este repositório:
```bash
git clone https://github.com/usuario/MauiAndroidApp.git
```

2. Entre na pasta do projeto:
```bash
   cd MauiAndroidApp
```

3. Restaure os pacotes:
```bash
    dotnet restore
```

4. Compile e rode no emulador Android:
```bash
    dotnet build -t:Run -f net8.0-android
```
