
![alt text](Assets/logo.png)

# iTemp - Aplicação multiplataforma com API em .NET EF + frontends com Vue.js e .NET MAUI.

---

> 🚨 **IMPORTANTE**
>
> A aplicação está rodando em uma EC2 na AWS (então por favor sem teste de stress, não quero que meu cartão chore):
> -  **Frontend:** http://15.229.3.190:5080/
> -  **Swagger:** http://15.229.3.190:5000/swagger/index.html
>
>  O Swagger está público apenas para testes. Em produção, isso seria restrito.

---

- Aplicação multiplataforma com backend sólido em DDD com princípios CLEAN.
- Frontend adaptável a diferentes tamanhos de tela.
- Aplicação .NET MAUI que viabiliza o acesso via multiplataformas (Windows, MAC, Android, IOS).

---

## 📑 Menu de Navegação

<details open>
<summary><strong>🔌 Backend (.NET 8)</strong></summary>

- [Visão Geral da API](#visão-geral-da-api)
- [Autenticação JWT](#autenticação)
- [Endpoints de Autenticação](#endpoints-de-autenticação)
- [Endpoints de Clima](#endpoints-de-clima)
- [Modelos de Dados](#modelos-de-dados)
- [Arquitetura em Camadas](#arquitetura-em-camadas)

</details>

<details open>
<summary><strong>🌐 Frontend Web (Vue.js + Vite)</strong></summary>

- [Autenticação & Autorização](#-autenticação--autorização)
- [Integração com API](#-integração-com-api)
- [Páginas & Funcionalidades](#️-páginas--funcionalidades)
- [Serviços](#-serviços)
- [Design & Styling](#-design--styling)
- [Testes](#️-testes)
- [Scripts Disponíveis](#-scripts-disponíveis)

</details>

<details open>
<summary><strong>📱 Mobile (MAUI .NET)</strong></summary>

- [Stack Tecnológico](#stack-tecnológico)
- [Autenticação & Segurança](#autenticação--segurança)
- [Estrutura de Páginas](#estrutura-de-páginas)
- [ViewModels & MVVM](#-viewmodels)
- [Services](#services-1)

</details>

---

## BACKEND: .NET 8

![SWAGGER](Assets/2026-04-05_22h17_21.png)



A API é uma aplicação .NET 8 construída com ASP.NET Core que permite registrar, armazenar e consultar temperaturas de cidades específicas ou coordenadas geográficas. A API utiliza arquitetura em camadas (Domain, Application, Infrastructure) com handlers dedicados e suporta autenticação JWT Bearer.

<B>Versão:</B> v1
<B>Protocolo:</B> HTTP/REST
<B>Porta Padrão:</B> 5000
<B>Porta Padrão Docker:</B> 5000
<B>Content-Type: application/json

---

### Autenticação
<B>Sistema de Autenticação:</B>
<B>Tipo:</B> JWT Bearer Token
<B>Header Requerido:</B> Authorization: Bearer {token}
<B>Configuração:</B> Validação de Issuer, Audience, Lifetime e Signing Key
<B>Endpoints Públicos:</B> /api/auth/register, /api/auth/login
<B>Endpoints Protegidos:</B> Todos os endpoints /api/weather


### Endpoints de Autenticação

#### 1. **POST** `/api/auth/register`
Cria uma nova conta de usuário.

**Request Body:**
```json
{
  "email": "usuario@exemplo.com",
  "password": "SenhaForte123!"
}
```

**Response (201 Created):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "usuario@exemplo.com"
}
```

**Códigos de Status:**
- `201 Created` - Usuário registrado com sucesso
- `400 Bad Request` - Email ou senha obrigatórios
- `409 Conflict` - Email já registrado no sistema

---

#### 2. **POST** `/api/auth/login`
Autentica com email e senha, retornando um token JWT.

**Request Body:**
```json
{
  "email": "usuario@exemplo.com",
  "password": "SenhaForte123!"
}
```

**Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "usuario@exemplo.com"
}
```

**Códigos de Status:**
- `200 OK` - Login bem-sucedido
- `401 Unauthorized` - Email ou senha inválidos

---

### Endpoints de Clima

> ⚠️ **Todos os endpoints de clima requerem autenticação JWT**

#### 3. **POST** `/api/weather/city`
Registra a temperatura atual de uma cidade.

**Query Parameters:**
| Parâmetro | Tipo | Padrão | Descrição |
|-----------|------|--------|-----------|
| `unit` | enum | `Celsius` | Unidade de temperatura (Celsius, Fahrenheit, Kelvin) |

**Request Body:**
```json
{
  "city": "São Paulo"
}
```

**Response (201 Created):**
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "city": "São Paulo",
  "latitude": -23.5505,
  "longitude": -46.6333,
  "temperature": 28.5,
  "unit": "Celsius",
  "recordedAt": "2026-04-05T14:30:00Z"
}
```

**Códigos de Status:**
- `201 Created` - Temperatura registrada com sucesso
- `400 Bad Request` - Nome da cidade obrigatório ou inválido
- `401 Unauthorized` - Token inválido ou expirado

**Fluxo Interno:**
1. Validação do nome da cidade
2. Extração do `userId` do token JWT
3. Busca de coordenadas via provedor de clima (OpenWeather ou Fake)
4. Armazenamento no banco de dados
5. Retorno com `Location` header apontando para `/api/weather/history?city=SãoPaulo`

---

#### 4. **POST** `/api/weather/coordinates`
Registra a temperatura a partir de coordenadas geográficas.

**Query Parameters:**
| Parâmetro | Tipo | Padrão | Descrição |
|-----------|------|--------|-----------|
| `unit` | enum | `Celsius` | Unidade de temperatura (Celsius, Fahrenheit, Kelvin) |

**Request Body:**
```json
{
  "latitude": -23.5505,
  "longitude": -46.6333
}
```

**Response (201 Created):**
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "city": "São Paulo",
  "latitude": -23.5505,
  "longitude": -46.6333,
  "temperature": 28.5,
  "unit": "Celsius",
  "recordedAt": "2026-04-05T14:30:00Z"
}
```

**Códigos de Status:**
- `201 Created` - Temperatura registrada com sucesso
- `400 Bad Request` - Coordenadas inválidas (latitude: -90 a 90, longitude: -180 a 180)
- `401 Unauthorized` - Token inválido ou expirado

**Fluxo Interno:**
1. Validação das coordenadas (ValueObject `Coordinates`)
2. Extração do `userId` do token JWT
3. Busca da cidade via provedor de clima
4. Armazenamento no banco de dados
5. Retorno com `Location` header

---

#### 5. **GET** `/api/weather/history`
Retorna histórico paginado de temperaturas com filtros opcionais. (Adicionei também a opção de visualizar todas as rotas pq percebi depois no front que não havia adicionado)

**Query Parameters:**
| Parâmetro | Tipo | Padrão | Obrigatório | Descrição |
|-----------|------|--------|-------------|-----------|
| `city` | string | - | Não | Filtra por nome de cidade |
| `latitude` | double | - | Não | Filtra por latitude |
| `longitude` | double | - | Não | Filtra por longitude |
| `unit` | enum | `Celsius` | Não | Unidade para conversão (Celsius, Fahrenheit, Kelvin) |
| `page` | int | 1 | Não | Número da página |
| `pageSize` | int | 10 | Não | Quantidade de itens por página |

**Exemplos de Requisição:**

*Buscar por cidade:*
```
GET /api/weather/history?city=São%20Paulo&page=1&pageSize=10&unit=Celsius
```

*Buscar por coordenadas:*
```
GET /api/weather/history?latitude=-23.5505&longitude=-46.6333&page=1&pageSize=20&unit=Fahrenheit
```

**Response (200 OK):**
```json
{
  "items": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440000",
      "city": "São Paulo",
      "latitude": -23.5505,
      "longitude": -46.6333,
      "temperature": 28.5,
      "unit": "Celsius",
      "recordedAt": "2026-04-05T14:30:00Z"
    },
    {
      "id": "550e8400-e29b-41d4-a716-446655440001",
      "city": "São Paulo",
      "latitude": -23.5505,
      "longitude": -46.6333,
      "temperature": 26.8,
      "unit": "Celsius",
      "recordedAt": "2026-04-04T18:15:00Z"
    }
  ],
  "totalCount": 45,
  "page": 1,
  "pageSize": 10,
  "totalPages": 5
}
```

**Códigos de Status:**
- `200 OK` - Histórico retornado com sucesso
- `400 Bad Request` - Cidade ou coordenadas obrigatórias; coordenadas inválidas
- `401 Unauthorized` - Token inválido ou expirado

**Regras de Filtro:**
- `city` OU (`latitude` E `longitude`) devem ser fornecidos
- Se ambos forem fornecidos, `city` tem prioridade
- A conversão de temperatura ocorre sempre conforme o parâmetro `unit`

---

### Modelos de Dados

#### **TemperatureUnit** (Enum)
```
Celsius = 0 (padrão)
Fahrenheit = 1
Kelvin = 2
```

#### **WeatherReadingDto** (Response)
```json
{
  "id": "guid",
  "city": "string | null",
  "latitude": "double | null",
  "longitude": "double | null",
  "temperature": "decimal",
  "unit": "string (Celsius|Fahrenheit|Kelvin)",
  "recordedAt": "datetime (ISO 8601)"
}
```

#### **PagedResult<T>** (Response Paginada)
```json
{
  "items": "T[]",
  "totalCount": "int (total de registros)",
  "page": "int (número da página atual)",
  "pageSize": "int (itens por página)",
  "totalPages": "int (calculado: ceil(totalCount / pageSize))"
}
```

#### **AuthResponse** (Auth)
```json
{
  "token": "string (JWT Token)",
  "email": "string"
}
```

---

### Estrutura Arquitetural

#### Camadas

| Camada | Responsabilidade |
|--------|-----------------|
| **Presentation** (api) | Controllers, DTOs de request |
| **Application** | Handlers, Commands, Queries, DTOs de response |
| **Domain** | Entities, Value Objects, Enums, Exceptions |
| **Infrastructure** | Data Access, Migrations, Providers (OpenWeather/Fake) |

#### Padrões Implementados

- **CQRS Simplificado:** Commands para escritas (`RegisterByCity`, `RegisterByCoordinates`), Queries para leituras (`GetHistory`)
- **Handler Pattern:** `RegisterByCityHandler`, `RegisterByCoordinatesHandler`, `GetHistoryHandler`, `RegisterUserHandler`, `LoginHandler`
- **Repository Pattern:** `IWeatherRepository` abstrai acesso a dados
- **Value Objects:** `Coordinates` para validação de latitude/longitude
- **DTO Pattern:** Separação clara entre modelos de request/response

---

### Fluxo de Requisição Típico

```
1. Cliente faz request (ex: POST /api/weather/city)
2. Middleware valida token JWT
3. Controller extrai userId do token
4. Controller valida dados de entrada
5. Handler processa a lógica
6. Repository persiste ou consulta dados
7. DTO converte dados para response
8. Response retorna ao cliente
```

---

### Configuração & Health Check

#### Swagger Documentation
- URL: `http://localhost:5000/swagger`
- Auto-gera documentação dos endpoints com suporte a Bearer token

#### Health Check
- Endpoint: `GET /health`
- Sem autenticação requerida
- Response: `{ "status": "Healthy" }`

#### CORS
- Configurado para aceitar qualquer origem
- Todos os métodos HTTP permitidos por ser apenas um projeto

---

### Persistência de Dados

#### Banco de Dados
- **ORM:** Entity Framework Core 8
- **Migrações Automáticas:** Aplicadas ao startup
- **Retry Logic:** Até 5 tentativas (3s entre tentativas) se BD indisponível

#### Armazenamento
- Temperatures registradas por usuário
- Histórico de até 30 dias (implementação em aplicação)

---

### Casos de Uso

#### 1. **Registrar temperatura de uma cidade**
1. Login → obter token
2. POST `/api/weather/city` com nome
3. Sistema busca coordenadas via OpenWeather
4. Armazena registro
5. Retorna dados completos

#### 2. **Registrar temperatura por coordenadas**
1. Login → obter token
2. POST `/api/weather/coordinates` com lat/long
3. Sistema converte para nome da cidade
4. Armazena registro
5. Retorna dados completos

#### 3. **Consultar histórico**
1. Login → obter token
2. GET `/api/weather/history?city=São%20Paulo&page=1&unit=Fahrenheit`
3. Sistema retorna 10 primeiros registros (paginado)
4. Temperatura automaticamente convertida para Fahrenheit

---

### Validações e Tratamento de Erros

#### Validações de Input
- ✅ Email obrigatório e formato válido
- ✅ Senha obrigatória
- ✅ Cidade obrigatória e não vazia
- ✅ Latitude: -90 ≤ lat ≤ 90
- ✅ Longitude: -180 ≤ long ≤ 180

#### Exceções
- `DomainException` - Erros de lógica de negócio
- `UnauthorizedAccessException` - Falha de autenticação
- `InvalidOperationException` - Email duplicado

---

### 📡 Exemplo de Uso Completo (cURL)

#### 1. Registrar usuário
```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "teste@exemplo.com",
    "password": "Senha123!"
  }'
```

#### 2. Login
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "teste@exemplo.com",
    "password": "Senha123!"
  }'
```

**Resposta:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "teste@exemplo.com"
}
```

#### 3. Registrar temperatura por cidade
```bash
curl -X POST "http://localhost:5000/api/weather/city?unit=Celsius" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." \
  -H "Content-Type: application/json" \
  -d '{
    "city": "São Paulo"
  }'
```

#### 4. Consultar histórico
```bash
curl -X GET "http://localhost:5000/api/weather/history?city=São%20Paulo&page=1&pageSize=10&unit=Celsius" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

## FRONTEND: Vue.js + VITE

O APP é uma aplicação web moderna desenvolvida em **Vue 3** com **TypeScript** que permite visualizar, registrar e consultar temperaturas de cidades específicas ou coordenadas geográficas. A aplicação utiliza um sistema de roteamento protegido, gerenciamento de estado com Pinia e integração com a API .NET. O Dashboard inicial é mockado com alguns itens com random, porém os itens do menu funcionam com requisições API. OBS: Deixei os dados mockados ali só pra dar uma floreada na interface e pelo tempo de produção. O design eu deixei o mais responsívo possível (pode ser que eu tenha deixado algum grid bugado, mas tentei deixar o mais correto possível.).

**Versão:** 0.0.0
**Framework:** Vue 3 + TypeScript
**Build Tool:** Vite
**State Management:** Pinia
**Styling:** Tailwind CSS v4
**UI Icons:** Heroicons Vue

![Dashboard](Assets/2026-04-05_22h19_43.png)

## 🔐 Autenticação & Autorização

### Fluxo de Autenticação

```
1. Usuário acessa /login
2. Insere email e senha
3. AuthService faz POST /api/auth/login
4. Token JWT recebido e armazenado em localStorage
5. AuthStore atualizado
6. Router redireciona para /
```

### Proteção de Rotas

**Router Guard (beforeEach):**
- ✅ Se rota requer `meta.requiresAuth` e usuário não autenticado → redireciona para `/login`
- ✅ Se usuário autenticado tenta acessar login/register → redireciona para `/`
- ✅ Query param `redirect` preserva rota de origem após login

**AuthStore (Pinia):**
```typescript
interface User {
  email: string;
  token: string;
}

state: {
  user: User | null
  token: string | null (localStorage)
  isLoading: boolean
}

actions:
- register(email, password)
- login(email, password)
- logout()
```

---

## 📡 Integração com API

### Cliente HTTP (Axios)

**Arquivo:** `src/shared/services/api.ts`

```typescript
const apiClient = axios.create({
  baseURL: VITE_API_URL,  // Variável de ambiente
  headers: {
    'Content-Type': 'application/json'
  }
});

// Interceptor de Request
- Injeta token JWT do localStorage no header Authorization
- Token incluído como: Bearer {token}

// Interceptor de Response
- Trata erros automaticamente
- Log de erros em console

// Wrapper genérico
api.get<T>(url, params?)    → Promise<T>
api.post<T>(url, data?)     → Promise<T>
api.put<T>(url, data?)      → Promise<T>
api.delete<T>(url)          → Promise<T>
```

---

## 🌡️ Páginas & Funcionalidades

### 1. **Página de Login** (`/login`)

**Arquivo:** `src/modules/auth/views/AuthPage.vue`

**Funcionalidades:**
- ✅ Input de email e senha
- ✅ Validação básica (obrigatórios)
- ✅ Estado de loading durante requisição
- ✅ Link para registro
- ✅ Redirecionamento automático se já autenticado

**Design:**
- Background: `emerald-100`
- Card branca com sombra
- Botão emerald ao hover
- Responsive: Mobile-first com breakpoint md

---

### 2. **Página de Registro** (`/registrar`)

**Arquivo:** `src/modules/auth/views/RegisterPage.vue`

**Funcionalidades:**
- ✅ Criação de nova conta
- ✅ Campos email e senha
- ✅ Tratamento de erro (email duplicado)
- ✅ Redirecionamento para home após sucesso

---

### 3. **Dashboard Home** (`/`)

**Arquivo:** `src/modules/temperature/views/HomePage.vue`

**Funcionalidades:**
- ✅ KPIs em cards (temp média, umidade, vento, condição)
- ✅ Gráficos Chart.js:
  - **Line Chart:** Tendência de temperatura (Dom-Sáb)
  - **Bar Chart:** Umidade por região (Americas, Europa, Asia, Africa, Oceania)
  - **Doughnut Chart:** Distribuição de condições climáticas

**Dados:** Mockados para demonstração

**Componentes:**
- `Title.vue` - Cabeçalho com título e subtítulo
- `Line`, `Bar`, `Doughnut` (vue-chartjs)

**Grid Layout:**
- Desktop: 1x4 para KPIs, 3 colunas para gráficos
- Tablet: 2x2 para KPIs, responsive
- Mobile: 1 coluna para tudo

---

### 4. **Busca por Cidade** (`/cidade`)


**Arquivo:** `src/modules/temperature/views/CidadePage.vue`

**Funcionalidades:**
- ✅ Input de texto para nome da cidade
- ✅ Seletor de unidade (Celsius/Fahrenheit/Kelvin)
- ✅ Botão "Buscar"
- ✅ Exibição de resultado:
  - Cidade
  - Temperatura
  - Data/hora formatada

**Fluxo:**
1. Usuário digita cidade
2. Seleciona unidade
3. Clica "Buscar"
4. `TemperatureService.recordTemperatureByCity()` chamado
5. Resultado exibido em card

**Validações:**
- ✅ Campo obrigatório (não permite busca vazia)

---

### 5. **Busca por Mapa** (`/mapa`)

![alt text](Assets/2026-04-05_22h20_10.png)

**Arquivo:** `src/modules/temperature/views/MapaPage.vue`

**Funcionalidades:**
- ✅ Visualização de mapa com Leaflet
- ✅ Seleção de localização por coordenadas
- ✅ Exibição de temperatura na localização

**Componente Mapa:** `src/shared/components/MapViewer.vue`

---

### 6. **Histórico de Temperaturas** (`/historico`)

![historico](Assets/2026-04-05_22h31_49.png)

**Arquivo:** `src/modules/temperature/views/HistoricoPage.vue`

**Funcionalidades Principais:**
- ✅ Toggle entre "Por Cidade" e "Por Coordenadas"
- ✅ Busca paginada (10 itens por página)
- ✅ Seletor de unidade (Celsius/Fahrenheit/Kelvin)
- ✅ Conversão automática de temperatura

**Formulário de Busca:**

*Modo Cidade:*
```
[Input: Cidade] [Dropdown: Unidade] [Botão: Buscar]
```

*Modo Coordenadas:*
```
[Input: Latitude] [Input: Longitude] [Dropdown: Unidade] [Botão: Buscar]
```

**Tabela de Resultados:**
| Coluna | Tipo | Descrição |
|--------|------|-----------|
| Cidade | string | Nome da cidade (null = "—") |
| Latitude | number | Coordenada (null = "—") |
| Longitude | number | Coordenada (null = "—") |
| Temperatura | decimal | Valor + unidade |
| Data | datetime | Formatado em pt-BR |

**Paginação:**
```
[Botão: Anterior] [Página X de Y] [Botão: Próxima]
```
- Botões desabilitados nos limites (primeira/última página)
- Carrega dados ao clicar em próxima/anterior

**Estados:**
- ✅ Carregando: spinner/button disabled
- ✅ Sucesso: tabela com dados
- ✅ Vazio: mensagem "Nenhum registro encontrado"

---

## 🔌 Serviços

### AuthServices

**Arquivo:** `src/modules/auth/services/AuthServices.ts`

```typescript
export const AuthService = {
  register(data: { email: string; password: string }): Promise<AuthResponse>,
  login(data: { email: string; password: string }): Promise<AuthResponse>
}
```

**Endpoints:**
- `POST /api/auth/register`
- `POST /api/auth/login`

**Response:**
```typescript
{
  token: string;
  email: string;
}
```

---

### TemperatureServices

**Arquivo:** `src/modules/temperature/services/TemperatureServices.ts`

```typescript
export enum TemperatureUnit {
  Celsius = 0,
  Fahrenheit = 1,
  Kelvin = 2
}

export interface TemperatureResponse {
  id: string;
  city: string | null;
  latitude: number | null;
  longitude: number | null;
  temperature: number;
  unit: 'Celsius' | 'Fahrenheit' | 'Kelvin';
  recordedAt: string;
}

export const TemperatureService = {
  // Registra temperatura por cidade
  recordTemperatureByCity(
    data: { city: string },
    unit: TemperatureUnit
  ): Promise<TemperatureResponse>,

  // Registra temperatura por coordenadas
  recordTemperatureByLatLong(
    data: { latitude: number; longitude: number },
    unit: TemperatureUnit
  ): Promise<TemperatureResponse>,

  // Busca histórico por cidade
  getHistoryTemperaturebyCity(
    city: string,
    page: number,
    size: number,
    unit: TemperatureUnit
  ): Promise<PaginatedResponse<TemperatureResponse>>,

  // Busca histórico por coordenadas
  getHistoryTemperaturebyCoordinates(
    latitude: number,
    longitude: number,
    page: number,
    size: number,
    unit: TemperatureUnit
  ): Promise<PaginatedResponse<TemperatureResponse>>
}
```

**Endpoints:**
- `POST /api/weather/city?unit={unit}`
- `POST /api/weather/coordinates?unit={unit}`
- `GET /api/weather/history?city={city}&page={page}&pageSize={size}&unit={unit}`
- `GET /api/weather/history?latitude={lat}&longitude={lon}&page={page}&pageSize={size}&unit={unit}`

---

## 📊 Tipos de Dados

### PaginatedResponse

```typescript
interface PaginatedResponse<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}
```

---

## 🎨 Design & Styling

### Tailwind CSS v4

**Cores Principais:**
- **Emerald:** `emerald-100`, `emerald-500`, `emerald-600`, `emerald-700`, `emerald-800`
- **Cinza:** `gray-200`, `gray-500`, `gray-600`, `gray-700`, `gray-800`
- **Azul:** `blue-500`
- **Laranja:** `amber-400` (charts)

**Componentes:**
- Cards: `bg-white rounded-xl p-4 shadow-sm`
- Inputs: `border p-2 rounded`
- Botões: `bg-emerald-500 hover:bg-emerald-600 text-white`
- Tabelas: Header `bg-emerald-800 text-white`
- Responsive: `grid-cols-1 md:grid-cols-2 lg:grid-cols-4`

### Tailwind Plugins
- `@tailwindcss/vite` - Integração com Vite

---

## 🧪 Testes

### Unit Tests
**Framework:** Vitest + Vue Test Utils

```bash
npm run test:unit
```

**Arquivo de Exemplo:** `src/__tests__/App.spec.ts`

### E2E Tests
**Framework:** Playwright

```bash
npm run test:e2e
```

**Configuração:** `playwright.config.ts`

---

## 📦 Dependências Principais

| Dependência | Versão | Uso |
|-------------|--------|-----|
| `vue` | 3.5.31 | Framework |
| `vue-router` | 5.0.4 | Roteamento |
| `pinia` | 3.0.4 | State Management |
| `axios` | 1.14.0 | HTTP Client |
| `tailwindcss` | 4.2.2 | Styling |
| `chart.js` | 4.5.1 | Gráficos |
| `vue-chartjs` | 5.3.3 | Wrapper Vue para Chart.js |
| `leaflet` | 1.9.4 | Mapas |
| `@heroicons/vue` | 2.2.0 | Ícones |
| `vee-validate` | 4.15.1 | Validação de formulários |
| `@vee-validate/zod` | 4.15.1 | Esquema com Zod |
| `zod` | 3.25.76 | Validação de schema |
| `@vueuse/core` | 14.2.1 | Composables utilitários |

**DevDependencies:**
- `@vitejs/plugin-vue` - Suporte Vue em Vite
- `@vitejs/plugin-vue-jsx` - Suporte JSX/TSX
- `typescript` - Type checking
- `eslint` + `eslint-plugin-vue` - Linting
- `oxlint` - Linter ultrarrápido
- `prettier` - Code formatter
- `@playwright/test` - E2E testing
- `@vitest/eslint-plugin` - Vitest + ESLint
- `vite-plugin-vue-devtools` - Vue DevTools

---

## 🚀 Scripts Disponíveis

```bash
# Desenvolvimento
npm run dev                # Inicia servidor Vite (http://localhost:5173)

# Produção
npm run build             # Build otimizado (type-check + Vite build)
npm run build-only        # Apenas build sem type-check
npm run preview           # Preview da build de produção

# Qualidade de Código
npm run lint              # Roda oxlint + eslint com --fix
npm run lint:oxlint       # Apenas oxlint
npm run lint:eslint       # Apenas eslint
npm run format            # Formata com Prettier

# Type Checking
npm run type-check        # Executa vue-tsc --build
```

---

## 🌍 Variáveis de Ambiente

**Arquivo:** `.env`

```env
VITE_API_URL=http://localhost:5000
```

Utilizada em `src/shared/services/api.ts` para configurar baseURL do axios.

---

## 📱 Responsividade

### Breakpoints (Tailwind)
- **Mobile:** < 768px (default)
- **Tablet:** md (768px) - `md:grid-cols-2`, `md:col-span-2`
- **Desktop:** lg (1024px) - `lg:grid-cols-3`, `xl:grid-cols-3`
- **Extra Large:** 2xl (1536px)

### Implementação
- Grid fluido com `grid-cols-1 md:grid-cols-2 lg:grid-cols-4`
- Width: `w-full` ou `max-w-md`
- Gap responsivo: `gap-2` / `gap-4` / `gap-6`

---

## 🔄 Fluxos Principais

### Fluxo 1: Login
```
1. Usuário acessa /login
2. Preenche email e senha
3. Clica "Entrar"
4. AuthStore.login() chamado
5. AuthService.login() faz POST /api/auth/login
6. Token armazenado em localStorage
7. Router.push('/') redireciona
```

### Fluxo 2: Registrar Temperatura por Cidade
```
1. Acessa /cidade
2. Digita nome da cidade
3. Seleciona unidade
4. Clica "Buscar"
5. TemperatureService.recordTemperatureByCity() chamado
6. POST /api/weather/city com cidade
7. Resultado exibido na tela
```

### Fluxo 3: Consultar Histórico
```
1. Acessa /historico
2. Escolhe tipo: cidade ou coordenadas
3. Preenche critério de busca
4. Seleciona unidade
5. Clica "Buscar"
6. Primeira página carregada (10 itens)
7. Navega com Anterior/Próxima
8. Dados convertidos conforme unidade selecionada
```

---

## 🛠️ Desenvolvimento Local

### Pré-requisitos
- Node.js: ^20.19.0 || >=22.12.0
- npm ou yarn

### Setup
```bash
# Instalar dependências
npm install

# Iniciar servidor de desenvolvimento
npm run dev

# Em outro terminal
npm run type-check  # Type checking em tempo real

# Ou em outro terminal
npm run lint        # Linting em tempo real
```

### Build para Produção
```bash
npm run build
npm run preview     # Testar build localmente
```

---

## 📡 Integração com Backend

### Configuração
1. Ajustar `.env` com URL correta da API
2. Certificar que API está rodando (porta 5000)
3. JWT_KEY deve ser o mesmo na API

### Fluxo de Token

![alt text](Assets/2026-04-05_22h20_04.png)

```
1. Client registra/loga
2. API retorna JWT
3. Client armazena em localStorage
4. Cliente injeta em Authorization header
5. API valida e retorna dados
6. Se token expirado/inválido, API retorna 401
7. Frontend pode redirecionar para login
```


## MAUI - Especificações Técnicas

Aplicação multiplataforma nativa desenvolvida com **.NET MAUI** que oferece acesso rápido e intuitivo às informações de temperatura de cidades ou coordenadas geográficas. A aplicação roda em iOS, Android, Windows e macOS com código C# compartilhado entre todas as plataformas.

![alt text](Assets/2026-04-05_22h16_53.png)

**Versão:** 1.0
**Framework:** .NET MAUI (C# 12 + XAML)
**Plataformas Suportadas:** iOS 11+, Android 21+, macOS 13.1+, Windows 10/11
**UI Toolkit:** MAUI Controls + Community Toolkit MVVM
**Armazenamento:** SecureStorage (nativo do MAUI)

## Stack Tecnológico

### Dependências Principais

| Pacote | Versão | Propósito |
|--------|--------|----------|
| `Microsoft.Maui.Controls` | 8.x | Framework UI principal |
| `Microsoft.Maui.Controls.Compatibility` | 8.x | Compatibilidade com componentes legados |
| `CommunityToolkit.Mvvm` | 8.4.2 | MVVM + Observable Properties |
| `System.Net.Http.Json` | 8.0.1 | Serialização JSON com HttpClient |
| `Microsoft.Extensions.Logging.Debug` | 8.0.1 | Logging em debug |

### Arquitetura de Camadas

```
Views (XAML)
    ↓
ViewModels (MVVM - CommunityToolkit)
    ↓
Services (HttpClient, API calls)
    ↓
Models (DTOs, Responses)
    ↓
Helpers (AuthGuard, Auth validation)
    ↓
External API (TemperaturaCidade API)
```

---

## Autenticação & Segurança

### Sistema de Autenticação

**Tipo:** JWT Bearer Token
**Armazenamento:** SecureStorage (nativo do MAUI)
**Chaves de Armazenamento:**
- `jwt_token` - Token JWT
- `user_email` - Email do usuário

### AuthGuard

**Arquivo:** `Helpers/AuthGuard.cs`

```csharp
public class AuthGuard
{
    public static async Task<bool> IsAuthenticated()
    {
        var token = await SecureStorage.GetAsync("jwt_token");
        return !string.IsNullOrEmpty(token);
    }

    public async Task AddAuthHeader()
    {
        var token = await _auth.GetToken();
        if (token != null)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
    }
}
```

### Fluxo de Login

```
1. Usuário insere email e senha em LoginPage
2. LoginViewModel.LoginCommand executado
3. AuthService.Login() chamado
4. POST /api/auth/login enviado
5. Token armazenado em SecureStorage
6. Shell.Current.GoToAsync("//home") navega para home
7. HomePage carregada com AppShell (menu ativado)
```

### Fluxo de Logout

```
1. MenuItem "🚪 Sair" clicado em AppShell
2. SecureStorage limpo (jwt_token e user_email removidos)
3. Shell.Current.GoToAsync("//login") navega para login
4. LoginPage exibida
```

---

## Estrutura de Páginas

![alt text](Assets/2026-04-05_22h16_24.png)

### 1. **LoginPage** (`Views/LoginPage.xaml`)

**Responsabilidade:** Autenticação de usuários
**ViewModel:** `LoginViewModel`

**Componentes:**
- **Header** - "iTemp" (branding)
- **Email Entry** - Input de email
- **Password Entry** - Input de senha (isPassword=true)
- **Login Button** - Executa `LoginCommand`
- **ActivityIndicator** - Spinner de carregamento
- **Message Label** - Exibe feedback (sucesso/erro)

**Binding:**
```xaml
Text="{Binding Email}"
Text="{Binding Password}"
Command="{Binding LoginCommand}"
IsEnabled="{Binding IsNotBusy}"
Text="{Binding Message}"
IsRunning="{Binding IsBusy}"
```

**Design:**
- Background: `#d0fae5` (verde claro)
- Card branca com border arredondado
- Cores: Verde (#007a55) para textos principais
- Responsivo: MaximumWidthRequest="400"

---

### 2. **HomePage** (`Views/HomePage.xaml`)

![alt text](Assets/2026-04-05_22h16_18.png)

**Responsabilidade:** Busca de temperatura em tempo real
**ViewModel:** `HomeViewModel`
**Shell Flyout:** Ativado (`Shell.FlyoutBehavior="Flyout"`)

**Seções:**

#### **Card 1: Buscar por Cidade**
```
[Entry: "Digite o nome da cidade"]
[Picker: Celsius | Fahrenheit | Kelvin]
[Button: "Obter Temperatura"]
```

**ViewModel Binding:**
```csharp
[ObservableProperty] private string city;
[ObservableProperty] private int fromUnitCity;
[RelayCommand] private async Task GetTemperatureByCity()
```

#### **Card 2: Buscar por Coordenadas**
```
[Entry: "Latitude"]
[Entry: "Longitude"]
[Picker: Celsius | Fahrenheit | Kelvin]
[Button: "Obter Temperatura"]
```

**ViewModel Binding:**
```csharp
[ObservableProperty] private string latitude;
[ObservableProperty] private string longitude;
[ObservableProperty] private int fromUnitCoord;
[RelayCommand] private async Task GetTemperatureByCoordinates()
```

#### **Card 3: Resultado**
```
{Binding Result}
Format: "Cidade\nTemp: XX°C\nData: dd/MM/yyyy HH:mm"
```

**Design:**
- ScrollView (conteúdo rolável)
- Borders com `StrokeShape="RoundRectangle 16"`
- Spacing entre cards
- ActivityIndicator durante carregamento

---

### 3. **HistoryPage** (`Views/HistoryPage.xaml`)

![alt text](Assets/2026-04-05_22h16_31.png)

**Responsabilidade:** Histórico paginado de buscas
**ViewModel:** `HistoryViewModel`
**Shell Flyout:** Ativado

**Componentes:**

#### **Seção de Filtros**
```
[Entry] Buscar por Cidade (opcional)
[Entry] Latitude (opcional)
[Entry] Longitude (opcional)
[Picker] Unidade de Temperatura
[Button] Pesquisar
```

#### **Mensagem de Resultado**
```
Label com resultado (visível com ShowResultMessage)
Ex: "Total: 45 resultado(s)"
```

#### **CollectionView (Histórico)**
```
ItemTemplate: Border com dados formatados
├─ DisplayLocation (cidade ou lat/lon)
├─ Temperature (valor + unit)
└─ RecordedAt (data/hora formatada)
```

**Formato do Item:**
```
┌─────────────────────────────────────┐
│ 📍 São Paulo | 🌡️ 28.5°Celsius       │ 
│ 📅 05/04/2026 14:30                 │
└─────────────────────────────────────┘
```

#### **Paginação**
```
[Button: ← Anterior] [Label: "Página X de Y"] [Button: Próximo →]
```

**Validações:**
- Botão "Anterior" desabilitado na página 1
- Botão "Próximo" desabilitado na última página
- Obrigatoriedade: Cidade OU (Latitude E Longitude)

---

## ViewModels (MVVM)

### LoginViewModel

**Padrão:** CommunityToolkit.Mvvm ObservableObject
**Propriedades Observáveis:**
- `Email` (string) - Email do usuário
- `Password` (string) - Senha
- `IsBusy` (bool) - Estado de carregamento
- `Message` (string) - Mensagem de feedback
- `IsNotBusy` (bool) - Propriedade calculada (inverso de IsBusy)

**Comandos:**
- `LoginCommand` - AsyncRelayCommand executando `OnLogin()`

**Lógica:**
```csharp
private async Task OnLogin()
{
    IsBusy = true;
    try {
        var response = await _authService.Login(Email, Password);
        if (response?.Token != null) {
            await Shell.Current.GoToAsync("//home");
        } else {
            Message = "Login ou senha inválidos.";
        }
    } catch (Exception ex) {
        Message = $"Erro: {ex.Message}";
    } finally {
        IsBusy = false;
    }
}
```

---

### HomeViewModel

**Padrão:** CommunityToolkit.Mvvm ObservableObject
**Enum:** `TemperatureUnit` (Celsius=0, Fahrenheit=1, Kelvin=2)

**Propriedades Observáveis:**
- `City` (string) - Nome da cidade
- `Latitude` (string) - Coordenada de latitude
- `Longitude` (string) - Coordenada de longitude
- `Result` (string) - Resultado formatado
- `IsBusy` (bool) - Estado de carregamento
- `FromUnitCity` (int) - Index da unidade (cidade)
- `FromUnitCoord` (int) - Index da unidade (coordenadas)

**Comandos:**
- `GetTemperatureByCityCommand` - Busca por cidade
- `GetTemperatureByCoordinatesCommand` - Busca por coordenadas

**Métodos Principais:**
```csharp
private async Task GetTemperatureByCity()
{
    // Valida entrada
    if (string.IsNullOrWhiteSpace(City)) return;

    // Obtém unidade selecionada
    var unit = ((TemperatureUnit)FromUnitCity).ToString();

    // Chama serviço
    var response = await _service.GetByCityAsync(City, unit);

    // Formata resultado
    Result = FormatResult(response);
}

private string FormatResult(ApiResponse r)
{
    var local = r.City ?? $"Lat: {r.Latitude}, Lon: {r.Longitude}";
    return $"{local}\nTemp: {r.Temperature} {r.Unit}\nData: {r.RecordedAt:dd/MM/yyyy HH:mm}";
}
```

---

### HistoryViewModel

**Padrão:** CommunityToolkit.Mvvm ObservableObject
**Persistência:** Paginação em memória (_currentPage, _totalPages)

**Propriedades Observáveis:**
- `WeatherHistory` (ObservableCollection<WeatherHistoryItem>) - Lista de histórico
- `SearchCity` (string) - Filtro por cidade
- `SearchLatitude` (string) - Filtro por latitude
- `SearchLongitude` (string) - Filtro por longitude
- `SelectedUnitIndex` (int) - Unidade selecionada
- `ResultMessage` (string) - Mensagem de resultado
- `ShowResultMessage` (bool) - Visibilidade da mensagem
- `PaginationInfo` (string) - Info paginada (somente leitura)

**Comandos:**
- `InitializeCommand` - Carrega dados ao inicializar página
- `SearchCommand` - Realiza busca (reset para página 1)
- `NextPageCommand` - Carrega próxima página
- `PreviousPageCommand` - Carrega página anterior

**Lógica de Paginação:**
```csharp
[RelayCommand]
public async Task Search()
{
    _currentPage = 1;  // Reset para primeira página
    await LoadPage();
}

[RelayCommand]
public async Task NextPage()
{
    if (_currentPage >= _totalPages) return;
    _currentPage++;
    await LoadPage();
}

private async Task LoadPage()
{
    var result = await _weatherService.GetHistoryAsync(
        SearchCity, SearchLatitude, SearchLongitude,
        SelectedUnitIndex, _currentPage, _pageSize: 10);

    WeatherHistory = new(result.Items.Select(x => new WeatherHistoryItem(x)));
    OnPropertyChanged(nameof(PaginationInfo));
}
```

**WeatherHistoryItem:**
```csharp
public class WeatherHistoryItem
{
    public string DisplayLocation { get; set; }
    public decimal Temperature { get; set; }
    public string Unit { get; set; }
    public DateTime RecordedAt { get; set; }

    // Formata "São Paulo" ou "Lat: -23.55, Lon: -46.63"
    public WeatherHistoryItem(ApiResponse response)
    {
        DisplayLocation = !string.IsNullOrWhiteSpace(response.City)
            ? response.City
            : response.Latitude.HasValue && response.Longitude.HasValue
                ? $"{response.Latitude:F2}, {response.Longitude:F2}"
                : "Local desconhecido";
    }
}
```

---

## Services

### AuthService

**Arquivo:** `Services/AuthService.cs`
**Responsabilidade:** Autenticação e token management

```csharp
public class AuthService
{
    private readonly HttpClient _httpClient;

    /// Realiza login do usuário
    public async Task<LoginResponse?> Login(string email, string password)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "/api/auth/login",
            new { email, password });

        if (!response.IsSuccessStatusCode) return null;

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

        // Armazena token de forma segura
        await SecureStorage.SetAsync("jwt_token", result.Token);
        await SecureStorage.SetAsync("user_email", result.Email);

        return result;
    }

    /// Recupera token do armazenamento seguro
    public async Task<string?> GetToken()
    {
        return await SecureStorage.GetAsync("jwt_token");
    }

    /// Logout - remove token e redireciona
    public async Task Logout()
    {
        SecureStorage.Remove("jwt_token");
        SecureStorage.Remove("user_email");
        await Shell.Current.GoToAsync("//login");
    }
}
```

---

### WeatherService

**Arquivo:** `Services/WeatherService.cs`
**Responsabilidade:** Chamadas à API de clima

```csharp
public class WeatherService
{
    private readonly HttpClient _http;
    private readonly AuthService _auth;

    // Adiciona header de autenticação antes de cada request
    private async Task AddAuthHeader()
    {
        var token = await _auth.GetToken();
        if (token != null)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
    }

    // Busca temperatura por cidade
    public async Task<ApiResponse?> GetByCityAsync(string city, string unit)
    {
        await AddAuthHeader();
        var response = await _http.PostAsJsonAsync(
            $"/api/weather/city?unit={unit}",
            new { City = city });

        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<ApiResponse>();
    }

    // Busca temperatura por coordenadas
    public async Task<ApiResponse?> GetByCoordinatesAsync(
        double latitude, double longitude, string unit)
    {
        await AddAuthHeader();
        var response = await _http.PostAsJsonAsync(
            $"/api/weather/coordinates?unit={unit}",
            new { Latitude = latitude, Longitude = longitude });

        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<ApiResponse>();
    }

    // Busca histórico paginado
    public async Task<PagedWeatherResponse?> GetHistoryAsync(
        string? city = null,
        double? latitude = null,
        double? longitude = null,
        int unit = 0,
        int page = 1,
        int pageSize = 10)
    {
        await AddAuthHeader();

        var queryParams = new List<string>
        {
            $"unit={unit}",
            $"page={page}",
            $"pageSize={pageSize}"
        };

        if (!string.IsNullOrWhiteSpace(city))
            queryParams.Add($"city={Uri.EscapeDataString(city)}");

        if (latitude.HasValue)
            queryParams.Add($"latitude={latitude.Value:F6}");

        if (longitude.HasValue)
            queryParams.Add($"longitude={longitude.Value:F6}");

        var query = string.Join("&", queryParams);
        var response = await _http.GetAsync($"/api/weather/history?{query}");

        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<PagedWeatherResponse>();
    }
}
```

---

## Models (DTOs)

### LoginResponse

```csharp
public class LoginResponse
{
    [JsonPropertyName("token")]
    public string Token { get; set; }

    [JsonPropertyName("email")]
    public string Email { get; set; }
}
```

### ApiResponse

```csharp
public class ApiResponse
{
    [JsonPropertyName("id")] public string Id { get; set; }
    [JsonPropertyName("city")] public string? City { get; set; }
    [JsonPropertyName("latitude")] public double? Latitude { get; set; }
    [JsonPropertyName("longitude")] public double? Longitude { get; set; }
    [JsonPropertyName("temperature")] public decimal Temperature { get; set; }
    [JsonPropertyName("unit")] public string Unit { get; set; }
    [JsonPropertyName("recordedAt")] public DateTime RecordedAt { get; set; }
}
```

### PagedWeatherResponse

```csharp
public class PagedWeatherResponse
{
    [JsonPropertyName("items")] public List<ApiResponse> Items { get; set; }
    [JsonPropertyName("totalCount")] public int TotalCount { get; set; }
    [JsonPropertyName("page")] public int Page { get; set; }
    [JsonPropertyName("pageSize")] public int PageSize { get; set; }
    [JsonPropertyName("totalPages")] public int TotalPages { get; set; }
}
```

---

## Roteamento


**Navegação:**
```csharp
await Shell.Current.GoToAsync("//home");       // Login → Home
await Shell.Current.GoToAsync("//history");    // Menu → Histórico
await Shell.Current.GoToAsync("//login");      // Logout
```

---

## Configuração (MauiProgram.cs)

### Setup da Aplicação

```csharp
public static MauiApp CreateMauiApp()
{
    var builder = MauiApp.CreateBuilder();

    builder
        .UseMauiApp<App>()
        .ConfigureFonts(fonts =>
        {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
        });

#if DEBUG
    builder.Logging.AddDebug();
#endif

    // HttpClient configurado com BaseAddress diferente por plataforma
#if ANDROID
    var baseAddress = "http://10.0.2.2:5000/";  // Android emulator loopback
#else
    var baseAddress = "http://localhost:5000/"; // iOS, Windows, macOS
#endif

    builder.Services.AddSingleton(new HttpClient
    {
        BaseAddress = new Uri(baseAddress)
    });

    // Services
    builder.Services.AddSingleton<AuthService>();
    builder.Services.AddSingleton<WeatherService>();
    builder.Services.AddSingleton<AuthGuard>();

    // ViewModels (Transient = nova instância por página)
    builder.Services.AddTransient<LoginViewModel>();
    builder.Services.AddTransient<HomeViewModel>();
    builder.Services.AddTransient<HistoryViewModel>();

    // Views
    builder.Services.AddTransient<LoginPage>();
    builder.Services.AddTransient<HomePage>();
    builder.Services.AddTransient<HistoryPage>();

    // Shell (Singleton = única instância)
    builder.Services.AddSingleton<AppShell>();

    return builder.Build();
}
```

---

## Design & Styling

### Tema de Cores

| Cor | Hex | Uso |
|-----|-----|-----|
| Verde Escuro | #007a55 | Textos principais, botões |
| Verde Claro | #d0fae5 | Background das páginas |
| Branco | #FFFFFF | Cards, borders |
| Cinza | #e5e7eb | Borders, separadores |
| Vermelho | #9f0712 | Mensagens de erro |

### Componentes Reutilizáveis

**Border:**
```xaml
<Border
    BackgroundColor="White"
    Stroke="#e5e7eb"
    StrokeThickness="1"
    StrokeShape="RoundRectangle 16"
    Padding="20">
    <!-- Conteúdo -->
</Border>
```

**Entry:**
```xaml
<Entry
    Placeholder="texto..."
    Keyboard="Default|Email|Numeric|..."
    IsPassword="False|True"
    Text="{Binding Property}" />
```

**Picker:**
```xaml
<Picker Title="Selecione" SelectedIndex="{Binding Index}">
    <Picker.Items>
        <x:String>Opção 1</x:String>
        <x:String>Opção 2</x:String>
    </Picker.Items>
</Picker>
```

---

## 📱 Suporte Multiplataforma

### BaseAddress por Plataforma

| Plataforma | URL | Razão |
|------------|-----|-------|
| **Android** | http://10.0.2.2:5000 | Emulator loopback para localhost |
| **iOS** | http://localhost:5000 | Simulator suporta localhost |
| **Windows** | http://localhost:5000 | Desktop direto |
| **macOS** | http://localhost:5000 | Desktop direto |

### SupportedOSPlatformVersion

```xml
<SupportedOSPlatformVersion Condition="...ios">11.0</SupportedOSPlatformVersion>
<SupportedOSPlatformVersion Condition="...android">21.0</SupportedOSPlatformVersion>
<SupportedOSPlatformVersion Condition="...maccatalyst">13.1</SupportedOSPlatformVersion>
<SupportedOSPlatformVersion Condition="...windows">10.0.17763.0</SupportedOSPlatformVersion>
```

---

## Build & Deployment

### Build por Plataforma

```bash
# Android
dotnet maui build -f net8.0-android -c Release

# iOS
dotnet maui build -f net8.0-ios -c Release

# macOS Catalyst
dotnet maui build -f net8.0-maccatalyst -c Release

# Windows
dotnet maui build -f net8.0-windows -c Release
```

### Run em Desenvolvimento

```bash
# Android (emulator padrão)
dotnet maui run -f net8.0-android

# iOS (simulator padrão)
dotnet maui run -f net8.0-ios

# Windows
dotnet maui run -f net8.0-windows
```

---

## Recursos & Assets

### Icons & Splash

- **App Icon:** `Resources/AppIcon/appicon.svg` (cor: #512BD4)
- **Splash Screen:** `Resources/Splash/splash.svg`

### Fonts

Localizadas em `Resources/Fonts/`:
- OpenSans-Regular.ttf
- OpenSans-Semibold.ttf

---

## Fluxos Principais

### Fluxo 1: Login → Home

```
LoginPage (inicial)
    ↓ [insere email/senha]
    ↓ [clica "Login"]
LoginViewModel.LoginCommand
    ↓
AuthService.Login()
    ↓ [POST /api/auth/login]
    ↓ [resposta com token]
SecureStorage.SetAsync("jwt_token")
    ↓
Shell.Current.GoToAsync("//home")
    ↓
HomePage (com AppShell flyout ativado)
    ↓
Menu com "Home" e "Histórico"
```

### Fluxo 2: Buscar Temperatura

```
HomePage (aberta)
    ↓ [preenche "São Paulo"]
    ↓ [seleciona "Celsius"]
    ↓ [clica "Obter Temperatura"]
HomeViewModel.GetTemperatureByCityCommand
    ↓
WeatherService.GetByCityAsync("São Paulo", "Celsius")
    ↓ [adiciona Bearer token]
    ↓ [POST /api/weather/city?unit=Celsius]
    ↓ [resposta com ApiResponse]
HomeViewModel.FormatResult()
    ↓ [formata: "São Paulo\nTemp: 28.5 Celsius\nData: 05/04/2026 14:30"]
Result property atualizado
    ↓
XAML Label reexibe com novo valor
```

### Fluxo 3: Consultar Histórico

```
HistoryPage (aberta)
    ↓ [insere "São Paulo"]
    ↓ [clica "Pesquisar"]
HistoryViewModel.SearchCommand
    ↓ [_currentPage = 1]
    ↓
WeatherService.GetHistoryAsync("São Paulo", null, null, 0, 1, 10)
    ↓ [GET /api/weather/history?city=SãoPaulo&page=1&pageSize=10&unit=Celsius]
    ↓ [resposta PagedWeatherResponse com 10 itens]
WeatherHistory = ObservableCollection<WeatherHistoryItem> preenchida
    ↓
CollectionView renderiza items
    ↓ [usuário clica "Próximo →"]
    ↓
HistoryViewModel.NextPageCommand
    ↓ [_currentPage = 2]
    ↓ [LoadPage() executa]
    ↓ [GET /api/weather/history?...&page=2&...]
    ↓
CollectionView atualizado com novos itens
```

---

## Armazenamento & Segurança

### SecureStorage (Nativo MAUI)

**Uso:** Armazenar tokens de forma segura

```csharp
// Salvar
await SecureStorage.SetAsync("jwt_token", token);

// Recuperar
var token = await SecureStorage.GetAsync("jwt_token");

// Remover
SecureStorage.Remove("jwt_token");
```

**Implementação por Plataforma:**
- **iOS:** Keychain
- **Android:** EncryptedSharedPreferences
- **Windows:** DPAPI (Data Protection API)
- **macOS:** Keychain

---

## Tratamento de Erros

### Try-Catch nos Services

```csharp
try
{
    var response = await _http.GetAsync(url);
    if (!response.IsSuccessStatusCode)
    {
        System.Diagnostics.Debug.WriteLine($"Erro HTTP {(int)response.StatusCode}");
        return null;
    }
    return await response.Content.ReadFromJsonAsync<T>();
}
catch (Exception ex)
{
    System.Diagnostics.Debug.WriteLine($"Erro: {ex.Message}");
    return null;
}
```
