using UnityEngine;

namespace Project
{
    [System.Serializable]
    public class SpeedToSegment
    {
        public SpeedToSegment(float duration) => _duration = duration;

        private float _duration;
        private float[] _distanceSegment = new float[50];

        /*
         * 
         * • скорость_сегмента = расстояние_сегмента / время_сегмента
         * расстояние_сегмента: Расстояние между двумя соседними точками.
         * время_сегмента: Время прохождения данного сегмента (рассчитанное по формуле выше).

         */
        public float[] SpeedSegment(Vector3[] path)
        {
            float[] speed = new float[100];

            for (int i = 0; i < path.Length; i++)
                speed[i] = _distanceSegment[i] / TimeSegment(path)[i];

            return speed;
        }

        private float[] TimeSegment(Vector3[] path)
        {
            float[] segment = new float[100];

            for (int i = 0; i < _distanceSegment.Length; i++)
                segment[i] = (_distanceSegment[i] / AllDistanceSegment(path)) * (_duration * path.Length);

            return segment;
        }

        private float DistanceSegment(Vector3[] path, int i) // dist = sqrt((x1-x2)^2 + (y1-y2)^2 + (z1-z2)^2)
        {
            var x = Mathf.Pow(path[i].x - path[i + 1].x, 2);
            var y = Mathf.Pow(path[i].y - path[i + 1].y, 2);
            var z = Mathf.Pow(path[i].z - path[i + 1].z, 2);

            return Mathf.Sqrt(x + y + z);
        }

        private float AllDistanceSegment(Vector3[] path)
        {
            float distance = 0;

            for (int i = 0; i < path.Length - 1; i++)
            {
                distance += DistanceSegment(path, i);
                _distanceSegment[i] = distance;
            }

            return distance;
        }
    }
}

/*
2. Формула для расчета времени:

• время_сегмента = (расстояние_сегмента / общее_расстояние) * общее_время

   * расстояние_сегмента: Расстояние между двумя соседними точками.
   * общее_расстояние: Суммарное расстояние от точки A до точки B.
   * общее_время: Время, за которое нужно пройти весь путь.
*/