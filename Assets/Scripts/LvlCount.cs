
using UnityEngine;

namespace Scripts
{
    public class LvlCount : MonoBehaviour
    {
        //хопа а тут мини дока. На каждом лвл в этом скрипте записан номер лвла, при кнопке "выйти" мы обращаемся сюда, берём лвл и сохраняем, а в меню уже выводим как лучши лал
        [SerializeField] private int _lvlCount;

        public int getLvl(int oldRecord)
        {
            if (_lvlCount > oldRecord)
            {
                return _lvlCount;
            }
            return oldRecord;
        }
    }
}
