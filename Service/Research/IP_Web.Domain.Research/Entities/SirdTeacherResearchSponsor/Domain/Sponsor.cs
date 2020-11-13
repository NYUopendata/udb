using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entities.SirdTeacherResearchSponsor.Domain
{
    public class Sponsor
    {
        public string Id { get; private set; }
        public string Name { get; private set; }

        public int Dollar { get; set; }

        public Sponsor(string name,int dollar)
        {
            Name = name;
            Id= name switch
            {
                "教育部"=> "G1",
                "科技部"=> "G2",
                "經濟部" => "G3",
                "勞動部" => "G4",
                "農委會" => "G4",
                "其他政府部門" => "G6",
                "企業資助金額(B)" => "E",
                "其他單位資助金額(C)" => "O",
                "學校自籌金額(D)" => "S",
                _ => name
            };
            Dollar = dollar;
        }
    }
}
