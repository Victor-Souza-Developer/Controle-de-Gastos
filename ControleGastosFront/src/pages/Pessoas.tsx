import { useEffect, useState } from "react";

import API from "../services/api";
import type { Pessoa } from "../types/Pessoa";


function Pessoas() {

    const [pessoas, setPessoas] = useState<Pessoa[]>([]);

    const [nome, setNome] = useState("");
    const [idade, setIdade] = useState("");


    //buscar pessoas cadastradas no banco de dados
    async function listarPessoas() {

        const resposta = await fetch(`${API}/Pessoa`);

        const dados = await resposta.json();

        setPessoas(dados);

    }


    // Envia uma requisição POST para cadastrar uma nova pessoa no banco de dados
    async function cadastrarPessoa() {

        await fetch(`${API}/Pessoa`, {

            method: "POST",

            headers: {
                "Content-Type": "application/json"
            },

            body: JSON.stringify({

                nome,

                idade: Number(idade)

            })

        });


        setNome("");

        setIdade("");

        listarPessoas();

    }




    // Envia uma requisição DELETE para excluir uma pessoa do banco de dados
    async function excluirPessoa(id: number) {

        await fetch(`${API}/Pessoa/${id}`, {

            method: "DELETE"

        });


        listarPessoas();

    }


    // Carrega a lista quando a página é carregada
    useEffect(() => {

        listarPessoas();

    }, []);



    return (

        <div>


            <h2>
                Pessoas
            </h2>



            <div className="form">


                <input

                    placeholder="Nome"

                    value={nome}

                    onChange={e => setNome(e.target.value)}

                />



                <input

                    placeholder="Idade"

                    type="number"

                    value={idade}

                    onChange={e => setIdade(e.target.value)}

                />



                <button 
                    className="btn-primary"
                    onClick={cadastrarPessoa}
                >

                    Cadastrar

                </button>


            </div>




            <table>


                <thead>

                    <tr>

                        <th>ID</th>

                        <th>Nome</th>

                        <th>Idade</th>

                        <th>Ação</th>

                    </tr>

                </thead>



                <tbody>


                    {

                        pessoas.map(pessoa => (

                            <tr key={pessoa.id}>


                                <td>
                                    {pessoa.id}
                                </td>


                                <td>
                                    {pessoa.nome}
                                </td>


                                <td>
                                    {pessoa.idade}
                                </td>


                                <td>

                                    <button

                                        className="btn-danger"

                                        onClick={() => excluirPessoa(pessoa.id)}

                                    >

                                        Excluir

                                    </button>


                                </td>


                            </tr>

                        ))

                    }


                </tbody>


            </table>


        </div>

    );

}


export default Pessoas;