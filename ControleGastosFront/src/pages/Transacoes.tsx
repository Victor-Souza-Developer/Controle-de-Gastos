import { useEffect, useState } from "react";

import API from "../services/api";
import type { Transacao } from "../types/Transacao";
import type { Pessoa } from "../types/Pessoa";

function Transacoes() {

    const [transacoes, setTransacoes] = useState<Transacao[]>([]);
    const [pessoas, setPessoas] = useState<Pessoa[]>([]);

    const [descricao, setDescricao] = useState("");
    const [valor, setValor] = useState("");
    const [tipo, setTipo] = useState("Despesa");
    const [pessoaId, setPessoaId] = useState("");

    //Busca as transações e as pessoas cadastradas no banco
    async function carregarDados() {

        try {

            const respostaTransacoes = await fetch(`${API}/Transacoes`);
            const dadosTransacoes = await respostaTransacoes.json();

            setTransacoes(dadosTransacoes);


            const respostaPessoas = await fetch(`${API}/Pessoa`);
            const dadosPessoas = await respostaPessoas.json();

            setPessoas(dadosPessoas);

        } catch (erro) {

            console.log("Erro ao carregar dados:", erro);

        }

    }

    //Cadastra uma nova transação no banco
    async function cadastrarTransacao() {

        try {
            //Valida se foi selecionada uma pessoa e se a pessoa é menor de idade para cadastrar receita
            const pessoa = pessoas.find(p => p.id === Number(pessoaId));

            if (!pessoa) {

                alert("Selecione uma pessoa.");

                return;

            }

            if (pessoa.idade < 18 && tipo === "Receita") {

                alert("Menores de idade só podem cadastrar despesas.");

                return;

            }
            //Faz o post da transação no banco via API
            const resposta = await fetch(`${API}/Transacoes`, {

                method: "POST",

                headers: {
                    "Content-Type": "application/json"
                },

                body: JSON.stringify({

                    descricao,
                    valor: Number(valor),
                    tipo,
                    pessoaId: Number(pessoaId)

                })

            });


            if (!resposta.ok) {

                const erro = await resposta.text();

                alert(erro);

                return;

            }


            setDescricao("");
            setValor("");
            setTipo("Despesa");
            setPessoaId("");

            carregarDados();

        } catch (erro) {

            console.log("Erro ao cadastrar:", erro);

        }

    }

    //Carrega os dados ao montar a página
    useEffect(() => {

        carregarDados();

    }, []);


    return (

        <div>

            <h2>Transações</h2>

            <input
                placeholder="Descrição"
                value={descricao}
                onChange={e => setDescricao(e.target.value)}
            />

            <input
                placeholder="Valor"
                type="number"
                value={valor}
                onChange={e => setValor(e.target.value)}
            />

            <select
                value={tipo}
                onChange={e => setTipo(e.target.value)}
            >

                <option value="Despesa">
                    Despesa
                </option>

                <option value="Receita">
                    Receita
                </option>

            </select>


            <select
                value={pessoaId}
                onChange={e => setPessoaId(e.target.value)}
            >

                <option value="">
                    Selecione a pessoa
                </option>

                {pessoas.map(pessoa => (

                    <option
                        key={pessoa.id}
                        value={pessoa.id}
                    >
                        {pessoa.nome}
                    </option>

                ))}

            </select>


            <button onClick={cadastrarTransacao}>
                Salvar
            </button>


            <table border={1}>

                <thead>

                    <tr>

                        <th>Descrição</th>
                        <th>Valor</th>
                        <th>Tipo</th>
                        <th>Pessoa</th>

                    </tr>

                </thead>

                <tbody>

                    {transacoes.map(transacao => (

                        <tr key={transacao.id}>

                            <td>{transacao.descricao}</td>

                            <td>R$ {transacao.valor.toFixed(2)}</td>

                            <td>{transacao.tipo}</td>

                            <td>
                                {
                                    pessoas.find(
                                        pessoa => pessoa.id === transacao.pessoaId
                                    )?.nome
                                }
                            </td>

                        </tr>

                    ))}

                </tbody>

            </table>

        </div>

    );

}

export default Transacoes;