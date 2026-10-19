using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppHotelP1.Models
{
    // Model que representa o usuário cadastrado no app (nome, CPF, e-mail e senha)
    public class Usuario
    {
        // campos privados que guardam os valores já validados
        string? nome, cpf, email, senha;

        public string? Nome
        {
            get => nome;
            set
            {
                // se o nome estiver vazio (ou só com espaços), dispara a exception
                if (string.IsNullOrEmpty(value?.ToString().Trim()))
                {
                    throw new Exception("Informe o nome");
                }

                nome = value;
            }
        }

        public string? Cpf
        {
            get => cpf;
            set
            {
                // se estiver vazio, dispara a exception
                if (string.IsNullOrEmpty(value))
                {
                    throw new Exception("Informe o CPF");
                }

                // tira os pontos, o traço e os espaços digitados (ex.: 123.456.789-09 vira 12345678909)
                string numeros = value.Replace(".", "").Replace("-", "").Trim();

                // um CPF precisa ter exatamente 11 números
                if (numeros.Length != 11)
                {
                    throw new Exception("Informe um CPF válido com 11 números");
                }

                cpf = numeros;
            }
        }

        public string? Email
        {
            get => email;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new Exception("Informe um e-mail");
                }

                email = value;
            }
        }

        public string? Senha
        {
            get => senha;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new Exception("Informe uma senha");
                }

                senha = value;
            }
        }
    }
}
