using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NightFight_Server
{
    public class Character : INotifyPropertyChanged
    {
        private string _className = "";
        public string ClassName
        {
            get { return _className; }
            set { _className = value; OnPropertyChanged(nameof(ClassName)); }
        }
        private int _classId;
        public int ClassId
        {
            get { return _classId; }
            set { _classId = value; OnPropertyChanged(nameof(ClassId)); }
        }
        private int _hp = 0;
        public int Hp
        {
            get { return _hp; }
            set { _hp = value; OnPropertyChanged(nameof(Hp)); }
        }
        private int _mana = 0;
        public int Mana
        {
            get { return _mana; }
            set { _mana = value; OnPropertyChanged(nameof(Mana)); }
        }
        private int _attack = 0;
        public int Attack
        {
            get { return _attack; }
            set { _attack = value; OnPropertyChanged(nameof(Attack)); }
        }
        private int _physRes = 0;
        public int PhysRes
        {
            get { return _physRes; }
            set { _physRes = value; OnPropertyChanged(nameof(PhysRes)); }
        }
        private int _magicRes = 0;
        public int MagicRes
        {
            get { return _magicRes; }
            set { _magicRes = value; OnPropertyChanged(nameof(MagicRes)); }
        }
        private double _damageMultiplier = 1;
        public double DamageMultiplier
        {
            get { return _damageMultiplier; }
            set { _damageMultiplier = value; OnPropertyChanged(nameof(DamageMultiplier)); }
        }
        private double _magicPotency = 1;
        public double MagicPotency
        {
            get { return _magicPotency; }
            set { _magicPotency = value; OnPropertyChanged(nameof(MagicPotency)); }
        }
        private int _dodgeRating = 0;
        public int DodgeRating
        {
            get { return _dodgeRating; }
            set { _dodgeRating = value; OnPropertyChanged(nameof(DodgeRating)); }
        }

        public string[] imgPaths = { @"images\Berserker.jpg", @"images\Mage.jpg", @"images\Ranger.jpg", @"images\Monk.jpg" };
        public string imgPath;
        public string[] skillNames = new string[4];
        public int[] skillDamageValues = new int[4];
        public int[] skillTypes = new int[4]; // if 0 => physical ; 1 => magic ; 2 => misc
        public int[] skillManaCosts = new int[4];
        //public bool isReady;


        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        //List<string> attackNames = new List<string>();
        //List<int> attackValues = new List<int>();
        public Character(int id)
        {
            this.ClassId = id;
            Initialize(id);
        }
        private void Initialize(int id)
        {
            switch (id)
            {
                case 0: InitBarbarian(); break;
                case 1: InitMage(); break;
                case 2: InitRanger(); break;
                /*
            case 3: InitTemplar(); break;
            case 4: InitWarrior(); break;
            case 5: InitRogue(); break;
                */
                case 3: InitMonk(); break;
            }
            DamageMultiplier = 1;
            MagicPotency = 1;
        }
        private void InitBarbarian()
        {
            ClassName = "Barbarian";
            Hp = 150;
            Mana = 50;
            Attack = 80;
            PhysRes = 50;
            MagicRes = 20;
            skillNames = new string[] { "Basic Attack", "Slash", "Ancestral Slam", "Rage" };
            skillDamageValues = new int[] { 20, 30, 50, 0 };
            skillTypes = new int[] { 0, 0, 0, 2 };
            skillManaCosts = new int[] { 0, 10, 25, 15 };
            imgPath = @"images\Berserker.jpg";
        }
        private void InitMage()
        {
            ClassName = "Mage";
            Hp = 100;
            Mana = 150;
            Attack = 65;
            PhysRes = 20;
            MagicRes = 50;
            skillNames = new string[] { "Basic Attack", "Fireball", "Respite", "Shield" };
            skillDamageValues = new int[] { 20, 40, 0, 0 };
            skillTypes = new int[] { 0, 1, 2, 2 };
            skillManaCosts = new int[] { 0, 30, 0, 30 };
            imgPath = @"images\Mage.jpg";
        }
        private void InitRanger()
        {
            ClassName = "Ranger";
            Hp = 100;
            Mana = 50;
            Attack = 100;
            PhysRes = 30;
            MagicRes = 30;
            skillNames = new string[] { "Basic Attack", "Power shot", "Elemental Hit", "Veil" };
            skillDamageValues = new int[] { 20, 30, 50, 0 };
            skillTypes = new int[] { 0, 0, 1, 2 };
            skillManaCosts = new int[] { 0, 10, 20, 10 };
            imgPath = @"images\Ranger.jpg";
        }
        private void InitMonk()
        {
            ClassName = "Monk";
            Hp = 120;
            Mana = 70;
            Attack = 85;
            PhysRes = 40;
            MagicRes = 40;
            skillNames = new string[] { "Basic Attack", "Falcon Kick", "Spirit Strike", "Concentrate" };
            skillDamageValues = new int[] { 20, 30, 40, 0 };
            skillTypes = new int[] { 0, 0, 1, 2 };
            skillManaCosts = new int[] { 0, 10, 20, 30 };
            imgPath = @"images\Monk.jpg";
        }

        public static int CalculateDamageAndStats(Character attacker, Character defender, int skillId)
        {
            double damage = 0;
            attacker.Mana -= attacker.skillManaCosts[skillId];
            Random rnd = new Random(Guid.NewGuid().GetHashCode());
            int rand;
            rand = rnd.Next(1, 100);
            if (attacker.skillTypes[skillId] == 0) // physical
            {
                if (attacker.Attack > rnd.Next(1, 100))
                    if (defender.DodgeRating < rand)
                    {
                        damage = (int)((attacker.skillDamageValues[skillId] * attacker.DamageMultiplier * (100 - defender.PhysRes) / 100));
                    }
            }
            else if (attacker.skillTypes[skillId] == 1) // magic
            {
                damage = (attacker.skillDamageValues[skillId] * attacker.MagicPotency * (100 - defender.MagicRes) / 100);
            }
            else  //misc
            {
                switch (attacker.skillNames[skillId])
                {
                    case "Rage":
                        attacker.DamageMultiplier += 0.25; break;
                    case "Shield":
                        attacker.PhysRes += 15;
                        if (attacker.PhysRes > 95) attacker.PhysRes = 95;
                        attacker.MagicRes += 15;
                        if (attacker.MagicRes > 95) attacker.MagicRes = 95;
                        break;
                    case "Respite":
                        attacker.Mana += 30;
                        if (attacker.Mana > 150) attacker.Mana = 150;
                        break;
                    case "Veil":
                        attacker.DodgeRating += 15;
                        if (attacker.DodgeRating > 75) attacker.DodgeRating = 75;
                        break;
                    case "Concentrate":
                        attacker.PhysRes += 10;
                        if (attacker.PhysRes > 95) attacker.PhysRes = 95;
                        attacker.MagicRes += 10;
                        if (attacker.MagicRes > 95) attacker.MagicRes = 95;
                        attacker.DamageMultiplier += .2;
                        break;
                }
            }
            return (int)damage;
        }
        public static void CalculateStats(Character attacker, int skillId) // można wyjąć parametr: Character defender
        {
            attacker.Mana -= attacker.skillManaCosts[skillId];
            if (attacker.skillTypes[skillId] == 2)
            {
                switch (attacker.skillNames[skillId])
                {
                    case "Rage":
                        attacker.DamageMultiplier += 0.25; break;
                    case "Shield":
                        attacker.PhysRes += 15;
                        if (attacker.PhysRes > 95) attacker.PhysRes = 95;
                        attacker.MagicRes += 15;
                        if (attacker.MagicRes > 95) attacker.MagicRes = 95;
                        break;
                    case "Respite":
                        attacker.Mana += 30;
                        if (attacker.Mana > 150) attacker.Mana = 150;
                        break;
                    case "Veil":
                        attacker.DodgeRating += 15;
                        if (attacker.DodgeRating > 75) attacker.DodgeRating = 75;
                        break;
                    case "Concentrate":
                        attacker.PhysRes += 10;
                        if (attacker.PhysRes > 95) attacker.PhysRes = 95;
                        attacker.MagicRes += 10;
                        if (attacker.MagicRes > 95) attacker.MagicRes = 95;
                        attacker.DamageMultiplier += .2;
                        break;
                }
            }
        }

        public void CalculateStats(int skillId) // można wyjąć parametr: Character defender
        {
            Mana -= skillManaCosts[skillId];
            if (skillTypes[skillId] == 2)
            {
                switch (skillNames[skillId])
                {
                    case "Rage":
                        DamageMultiplier += 0.25; break;
                    case "Shield":
                        PhysRes += 15;
                        if (PhysRes > 95) PhysRes = 95;
                        MagicRes += 15;
                        if (MagicRes > 95) MagicRes = 95;
                        break;
                    case "Respite":
                        Mana += 30;
                        if (Mana > 150) Mana = 150;
                        break;
                    case "Veil":
                        DodgeRating += 15;
                        if (DodgeRating > 75) DodgeRating = 75;
                        break;
                    case "Concentrate":
                        PhysRes += 10;
                        if (PhysRes > 95) PhysRes = 95;
                        MagicRes += 10;
                        if (MagicRes > 95) MagicRes = 95;
                        DamageMultiplier += .2;
                        break;
                }
            }
        }
        /*
        private void InitTemplar()
        {
            className = "Templar";
            hp = 125;
            mana = 100;
            attack = 80;
            physRes = 40;
            magicRes = 40;
        }
        private void InitWarrior()
        {
            className = "Warrior";
            hp = 125;
            mana = 50;
            attack = 90;
            physRes = 40;
            magicRes = 20;
        }
        private void InitRogue()
        {
            className = "Rogue";
            hp = 100;
            mana = 100;
            attack = 90;
            physRes = 30;
            magicRes = 40;
        }
        */
    }
}
