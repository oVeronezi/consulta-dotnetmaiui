using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppHotel.Models
{
    public class Usuario
    {
        string? nome, email, senha;
        public string? Nome
        {
            get => nome;
            set
            {
                if (string.IsNullOrEmpty(value?.ToString().Trim()))
                {
                    throw new Exception("Informe o nome");
                }

                nome = value;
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
