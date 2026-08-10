import { useEffect, useState } from "react";
import API from "../services/api";


type PessoaTotal = {
    nome: string;
    receitas: number;
    despesas: number;
    saldo: number;
};


type TotaisResponse = {
    pessoas: PessoaTotal[];
    receitasGerais: number;
    despesasGerais: number;
    saldoGeral: number;
};


function Totais() {

    const [totais, setTotais] = useState<TotaisResponse | null>(null);

    //busca os totais de receitas, despesas e saldo de cada pessoa e o total geral
    async function buscarTotais() {

        try {

            const resposta = await fetch(`${API}/Totais`);

            const dados = await resposta.json();

            setTotais(dados);


        } catch (erro) {

            console.log("Erro ao buscar totais", erro);

        }

    }

    //executa a consulta ao abrir a página
    useEffect(() => {

        buscarTotais();

    }, []);



    if (!totais) {

        return <p>Carregando...</p>;

    }



    return (

        <div className="container">

            <div className="card">

                <h2>Totais</h2>


                <table>

                    <thead>

                        <tr>
                            <th>Pessoa</th>
                            <th>Receitas</th>
                            <th>Despesas</th>
                            <th>Saldo</th>
                        </tr>

                    </thead>


                    <tbody>

                        {totais.pessoas.map((pessoa, index) => (

                            <tr key={index}>

                                <td>{pessoa.nome}</td>

                                <td>R$ {pessoa.receitas.toFixed(2)}</td>

                                <td>R$ {pessoa.despesas.toFixed(2)}</td>

                                <td>R$ {pessoa.saldo.toFixed(2)}</td>

                            </tr>

                        ))}


                    </tbody>


                </table>


                <h3>Total Geral</h3>

                <p>
                    Receitas: R$ {totais.receitasGerais.toFixed(2)}
                </p>

                <p>
                    Despesas: R$ {totais.despesasGerais.toFixed(2)}
                </p>

                <p>
                    Saldo: R$ {totais.saldoGeral.toFixed(2)}
                </p>


            </div>

        </div>

    );

}


export default Totais;