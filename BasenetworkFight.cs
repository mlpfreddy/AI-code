using System;
using System.Collections;
using UnityEngine;

public class BasenetworkFight : MonoBehaviour
{

    int n_inputs = 4;
    int n_nuerons = 4;
    //if you try to change the nurons make sure to change the bias (fix later)(fixed)

    int n_nuerons2TEST = 5;

    float enemy = 0;   

    float up = 0;
    float down = 0;
    float left = 0;
    float right = 0;
    float shoot = 0;

    public float Xaxis = 0;
    public float Zaxis = 0;

    public float reward = 0;

    float highest = 0;

    float highestindex = 0;

    public float learningRate = 0.002f;

    float [] weightchange2 = new float [25];
    float [] weightchange = new float [4];

    public Bullet ouch;
    float highestindex2;

    float currentaction;

    float total = 0;

    float TIMEMOVETEST;

        float [] bias = new float [4];
        float [] bias2 = new float [5];


        float [] outputs = new float [4];
        
        float [] outputs2 = new float[5];

        float [][] weights = new float [4][];
        float [][] weights2 = new float[5][];
    
        public GameObject LookL;
        public GameObject LookC;
        public GameObject LookR;

        


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        

        

        for (int i = 0; i < n_nuerons; i++)
        {
            weights[i] = new float [n_inputs];

            
        }
        for (int i = 0; i < n_nuerons2TEST; i++)
        {
            weights2[i] = new float [5];

        }
  


        for (int neroun = 0; neroun < weights.Length; neroun++)
        {
            for (int inputs = 0; inputs < weights[neroun].Length; inputs++)
            {
                weights[neroun][inputs] = UnityEngine.Random.Range(-1f,1f);


                

                
            }
        }


        for (int neroun = 0; neroun < weights.Length; neroun++)
        {
            for (int inputs = 0; inputs < weights2[neroun].Length; inputs++)
            {
                weights2[neroun][inputs] = UnityEngine.Random.Range(-1f,1f);
                
                
                
            }
        }
            







         for(int i = 0; i < n_nuerons; i++)
        {
            bias[i] = UnityEngine.Random.Range(-1f, 1);
        }
        for (int i = 0; i < n_nuerons2TEST; i++)
        {
            bias2[i] = UnityEngine.Random.Range(-1f, 1);
        }

            //----------------------------
            
        
        
        StartCoroutine(waitforsome());
            
        
            


    }

    IEnumerator waitforsome()
    {
        while (true)
        {


            
            Ray CC = new Ray(LookC.transform.position, LookC.transform.forward);
            Ray RR = new Ray(LookR.transform.position, LookR.transform.forward);
            Ray LL = new Ray(LookL.transform.position, LookL.transform.forward);
            
            Physics.Raycast(CC, out RaycastHit hitInfoC, 100);
            Physics.Raycast(RR, out RaycastHit hitInfoR, 100);
            Physics.Raycast(LL, out RaycastHit hitInfoL, 100);

            

            if((hitInfoC.collider.gameObject.tag == "Team1") || (hitInfoL.collider.gameObject.tag == "Team1") || (hitInfoR.collider.gameObject.tag == "Team1") || hitInfoL.collider.gameObject.tag == "Team2" || hitInfoC.collider.gameObject.tag == "Team2" || hitInfoR.collider.gameObject.tag == "Team2")
            {
                enemy = 1;
                
            }
            else
            {
                enemy = 0;
            }
            
            //Debug.Log("WATCH OUT" + enemy);

            float [] inputs = {hitInfoC.distance, hitInfoL.distance, hitInfoR.distance, enemy};

            Array.Clear(outputs, 0, outputs.Length);
            Array.Clear(outputs2, 0, outputs2.Length);
        
        for (int i = 0; i < weights.Length; i++)
        {
            for (int x = 0; x < inputs.Length; x++)
            {
                outputs[i] += inputs[x] * weights[i][x];
            }
        }

        for(int i = 0; i < outputs.Length; i++)
        {
            outputs[i] = outputs[i] + bias[i];

            if(outputs[i] < 0)
            {
                outputs[i] = 0;

            }
            

        }




        for (int i = 0; i < weights2.Length; i++)
        {
            for (int x = 0; x < outputs.Length; x++)
            {
                outputs2[i] += outputs[x] * weights2[i][x];

            }
        }

        for(int i = 0; i < outputs2.Length; i++)
        {
            outputs2[i] = outputs2[i] + bias2[i];

           // if(outputs2[i] < 0)
           // {
           //     outputs2[i] = 0;

           // }
            

        }   

            highest = 0;
            total = 0;



            //This is softmax
            for (int i = 0; i < outputs2.Length; i++)
            {
                if(outputs2[i] > highest)
                {
                    highest = outputs2[i];

                }
            }
            for (int i = 0; i < outputs2.Length; i++)
            {
                outputs2[i] = outputs2[i] - highest;
            }

            for (int i = 0; i < outputs2.Length; i++)
            {
                outputs2[i] = (float)Math.Exp(outputs2[i]);
            }
            total = outputs2[0] + outputs2[1] + outputs2[2] + outputs2[3] + outputs2[4];

            for (int i = 0; i < outputs2.Length; i++)
            {
                outputs2[i] = outputs2[i] / total;
                //outputs2[i] = outputs2[i] * 100;
            }

            
            

            //for (int i = 0; i < outputs2.Length; i++)
            //{
            //    outputs2[i] = total / outputs2[i];
            //}

            up = outputs2[0];
            down = outputs2[1];
            left = outputs2[2] ;
            right = outputs2[3];
            shoot = outputs2[4];

            float [] whichone = {up,down,left,right,shoot};

            //highest = 0;
            //highestindex = 0;

            //for (int i = 0; i < whichone.Length; i++)
            //{
            //    if(whichone[i] > highest)
            //    {
            //        highest = whichone[i];
            //        highestindex = i;
            //    }
            //}

            highestindex = UnityEngine.Random.Range(0f, 1.0f);

            highestindex2 = highestindex / 1000;

            
            
            if (highestindex < outputs2[0])
            {
                Xaxis = 1;
                highestindex = 0;
                currentaction = 0;
                
            }
            else if (highestindex < outputs2[1] + outputs2[0])
            {
                Xaxis = -1;
                highestindex = 0;
                currentaction = 1;
                
            }
            else if (highestindex < outputs2[2] + outputs2[1] + outputs2[0])
            {
                Zaxis = 1;
                highestindex = 0;
                currentaction = 2;
                
            }
            else if (highestindex < outputs2[3] + outputs2[2] + outputs2[1] + outputs2[0])
            {
                Zaxis = -1;
                highestindex = 0;
                currentaction = 3;
                
            }
            else if (highestindex < outputs2[4] + outputs2[3] + outputs2[2] + outputs2[1] + outputs2[0])
            {
                ouch.shoot();
                highestindex = 0;
                currentaction = 4;
                
            }
                Debug.Log("picked me " + currentaction);

            
            //Debug.Log(string.Join(", ", outputs2));
            



            Debug.Log(string.Join(", ", outputs2));


        //Debug.Log(string.Join("output1   ", outputs));
        
        //Debug.Log(reward);

        
        for (int neroun = 0; neroun < outputs.Length; neroun++)
        {
            for (int test = 0; test < weights2[neroun].Length; test++)
            {
                if(test == currentaction)
                    {
                        weightchange2[test] = learningRate * reward * outputs[neroun] * (1 - outputs2[test]);
                    }
                
                else
                    {
                        weightchange2[test] = learningRate * reward * outputs[neroun] * -outputs2[test];
                    }
                //Debug.Log(learningRate + " " + reward + " " + weights2[neroun][test] + " " + (1 - highestindex2));
                weights2[neroun][test] = weights2[neroun][test] + weightchange2[test];
                //weightchange2[test] = 0;
            }
            
        }
        


        //reward = 0;
        highestindex2 = 0;
        currentaction = 0;
        //Xaxis = 0;  //this makes it so it doesnt move
        //Zaxis = 0;
        


        yield return new WaitForSeconds(3);
        }
    }

    
   
    
    public void addreward(float amount)
    {
        reward = amount;
    }

    public void OnDrawGizmos()
    {
        Gizmos.DrawLine(LookL.transform.position, LookL.transform.position + LookL.transform.forward *10);
        Gizmos.DrawLine(LookC.transform.position, LookC.transform.position + LookC.transform.forward *10);
        Gizmos.DrawLine(LookR.transform.position, LookR.transform.position + LookR.transform.forward *10);
    }

    
}
