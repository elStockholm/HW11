namespace HW11
{
    internal class Buildings
    {
        private Zdanie[] buildings = new Zdanie[10];
        private int count;

        public bool Add(Zdanie building)
        {
            if (building == null || count == buildings.Length || this[building.Num] != null)
            {
                return false;
            }

            buildings[count] = building;
            count++;
            return true;
        }

        public Zdanie this[int number]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (buildings[i].Num == number)
                    {
                        return buildings[i];
                    }
                }

                return null;
            }
        }
    }
}
