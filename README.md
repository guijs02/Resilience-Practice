# Resilience-Practice

## 📌 Descrição

O **Resilience-Practice** é um conjunto de projetos em C# focados em **práticas de resiliência**, especialmente **rate limiting**, simulação de falhas e testes de comportamento sob carga.  
A proposta é experimentar, validar e estudar como sistemas reagem sob estresse — algo essencial em arquiteturas modernas baseadas em microserviços.

---

## 📂 Estrutura do Repositório

O repositório contém os seguintes projetos:

### **`ConsoleApp1`**
Aplicativo de console utilizado para testes rápidos, execuções manuais ou validações específicas durante o desenvolvimento.

### **`PaymentApi`**
API que simula um serviço de pagamento.  
Serve como alvo para testes de resiliência, principalmente para cenários de *rate limiting* e validação de comportamento sob grande volume de requisições.

### **`Practicing`**
Projeto principal que centraliza as implementações das práticas de resiliência.  
É aqui que ficam os estudos e implementações de conceitos como:

- Rate Limiting  
- Retries  
- Tolerância a falhas  
- Estratégias de controle de carga  

### **`RateLimitTester`**
Projeto criado para **estressar APIs** e testar a efetividade do rate limiting configurado.  
Simula várias requisições em diferentes cenários para verificar:

- Respostas em cada nível de carga  
- Comportamento quando o limite é ultrapassado  
- Tempo de resposta  
- Código de status (ex.: `429 Too Many Requests`)

---

## 🚀 Funcionalidades e Conceitos Praticados

- **Rate Limiting**  
  Limitação de requisições por tempo — técnica essencial para evitar sobrecarga.

- **Testes de Resiliência**  
  Simulação de cenários onde a API recebe muito mais requisições do que o limite permitido.

- **Simulação de API crítica**  
  A `PaymentApi` funciona como um serviço real que precisa operar de forma confiável mesmo sob carga.

- **Execução controlada via Console**  
  Scripts simples de teste ou integrações temporárias.

---

## ▶️ Como Executar

### 1. Clonar o repositório
```bash
git clone https://github.com/guijs02/Resilience-Practice.git
cd Resilience-Practice
