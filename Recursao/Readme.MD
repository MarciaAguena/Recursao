# Recursão

Recursão é um método de resolução de problemas onde a solução depende de soluções para instâncias menores do mesmo problema. Em termos simples, uma função recursiva é uma função que chama a si mesma para resolver um problema menor, até que alcance um caso base onde a solução pode ser diretamente calculada.

### Fatorial Recursivo:

- O fatorial de `n` é a multiplicação dos números de 1 até `n`:

  $fatorial(n) = 1 \times 2 \times 3 \times \dots \times n-1 \times n$

- O fatorial pode ser entendido recursivamente da forma:

  $fatorial(n) = n \times fatorial(n-1)$

  $fatorial(n-1) = n \times fatorial(n-2)$

  $\vdots$

  $fatorial(2) = 2 \times fatorial(1)$

  $fatorial(1) = 1$

- **Exemplo:**

  $fatorial(5) = 5\times fatorial(4) = 5\times 4 = 120$

  $fatorial(4) = 4\times fatorial(3) = 4\times 3 = 24$

  $fatorial(3) = 3\times fatorial(2) = 3\times 2 = 6$

  $fatorial(2) = 2\times fatorial(1) = 2\times 1 = 2$

  $fatorial(1) = 1$

### Potência Recursiva:

- Podemos entender que a potência de um número $n^e$ 
e a multiplicação, $e$ vezes de $n$:

  $potencia(n,e) = n \times n \times n \times \dots \times n (e  \text{ vezes})$

- A potenciação pode ser entendida recursivamente da forma:

  $potencia(n,e) = n \times potencia(n,e-1)$

  $potencia(n,e-1) = n \times potencia(n,e-2)$

  $\vdots$

  $potencia(n,1) = n \times potencia(n,0)$


  $potencia(n,0) = 1$

- **Exemplo:**

    $potencia(5,3) = 5 \times potencia(5,2)$

    $potencia(5,2) = 5 \times potencia(5,1)$

    $potencia(5,1) = 5 \times potencia(5,0)$

    $potencia(5,0) = 1$

- Observe os exemplos na implementação [Classicas.cs](src/Classicas.cs).


## Como planejar uma recursão:
 1. Identificar a parte que se repete;
 2. Identificar quando a recursão deve parar;
 3. Sempre iniciar a recursão com o caso de parada e em seguida a repetição.

- **Exemplo:** Vamos fazer uma função recursiva que dado um valor n, imprime os números de n até 0.
    1. Identificar a parte que se repete:
        - Imprimir n e subtrair 1 dele.
    2. Identificar quando a recursão deve parar:
        - Quando n for 0, vamos imprimir e acabou.
    3. Sempre iniciar a recursão com o caso de parada e em seguida a repetição.
        - Se n==0, imprima n e termine
        - imprima n e chame a função com n-1
    - Veja a implementação em [Lacos.cs](src/Lacos.cs) e [Parenteses.cs](src/Parenteses.cs).

## Empilhar e Desempilhar
- Como podemos notar, a recursão é um processo de empilhar uma função várias vezes na *stack* de memória e quando atinge a condição de parada desempilhá-la.
- Podemos então perceber que o trecho de programa **antes da chamada de recursão**, será executado na **ordem de empilhamento**.
- O trecho de programa **após a chamada de recursão** será executado na **ordem inversa de empilhamento**
- O problema, no entanto é que apenas alguns problemas recursivos 
  empilham todas as chamadas e em seguida desempilham todas as chamadas. Uma grande parte deles há empilhamento e desempilhamento fazendo um vai-e-vem até atingir o fim da recursão.

- *Exemplos*:
  - [BuscaBinaria.cs](src/BuscaBinaria.cs);
  - [MergeSort.cs](src/MergeSort.cs);
  - [TorreHanoi.cs](src/TorreHanoi.cs);
