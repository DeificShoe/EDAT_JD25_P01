using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bogus;

namespace UI.NumerosAleatorios
{
    
    public class Empleado
    {
        private int _intNumero;
        private string _strNombre;
        private DateTime _dtmFechaNacimiento;
        private string _strSexo;
        private char _chrGrupo;
        private double _dblSueldo;
        private bool _blnSeguroMedico;
        private Faker<Empleado> faker;


        public int IntNumero { get => _intNumero; set => _intNumero = value; }
        public string StrNombre { get => _strNombre; set => _strNombre = value; }
        public DateTime DtmFechaNacimiento { get => _dtmFechaNacimiento; set => _dtmFechaNacimiento = value; }
        public string StrSexo { get => _strSexo; set => _strSexo = value; }
        public char ChrGrupo { get => _chrGrupo; set => _chrGrupo = value; }
        public double DblSueldo { get => _dblSueldo; set => _dblSueldo = value; }
        public bool BlnSeguroMedico { get => _blnSeguroMedico; set => _blnSeguroMedico = value; }

        

        public void GenerarDatos() {
            //Generar los datos aleatorios
            faker = new Faker<Empleado>()
                .RuleFor(o => o.IntNumero, f => f.Random.Number(1, 1000))
                .RuleFor(o => o.StrNombre, f => f.Name.FullName())
                .RuleFor(o => o.DtmFechaNacimiento, f => f.Date.Past(30, DateTime.Now.AddYears(-18)))
                .RuleFor(o => o.StrSexo, f => f.PickRandom(new[] { "Masculino", "Femenino" }))
                .RuleFor(o => o.ChrGrupo, f => f.PickRandom(new[] { 'A', 'B', 'C', 'D' }))
                .RuleFor(o => o.DblSueldo, f => Math.Round(f.Random.Double(30000, 120000), 2))
                .RuleFor(o => o.BlnSeguroMedico, f => f.Random.Bool());

            var fakePerson = faker.Generate();

            //Establecer los datos generados 

            this.IntNumero = fakePerson.IntNumero;
            this.StrNombre = fakePerson.StrNombre;
            this.DtmFechaNacimiento = fakePerson.DtmFechaNacimiento;
            this.StrSexo = fakePerson.StrSexo;
            this.ChrGrupo = fakePerson.ChrGrupo;
            this.DblSueldo = fakePerson.DblSueldo;
            this.BlnSeguroMedico = fakePerson.BlnSeguroMedico;



        }


    }
}
