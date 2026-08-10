import { useState } from "react";

import Pessoas from "./pages/Pessoas";
import Transacoes from "./pages/Transacoes";
import Totais from "./pages/Totais";


function App() {

    //Controla qual página será exibida no momento, podendo ser pessoas, transações ou totais
    const [pagina, setPagina] = useState("pessoas");


    return (

        <>


            <nav className="menu">

                <button onClick={() => setPagina("pessoas")}>
                    Pessoas
                </button>


                <button onClick={() => setPagina("transacoes")}>
                    Transações
                </button>


                <button onClick={() => setPagina("totais")}>
                    Totais
                </button>


            </nav>



            <div className="container">


                <h1>
                    Controle de Gastos Residenciais
                </h1>



                <div className="card">

                    //Exibe selecionda no menu
                    {
                        pagina === "pessoas" &&
                        <Pessoas />
                    }


                    {
                        pagina === "transacoes" &&
                        <Transacoes />
                    }


                    {
                        pagina === "totais" &&
                        <Totais />
                    }


                </div>


            </div>


        </>

    );

}


export default App;