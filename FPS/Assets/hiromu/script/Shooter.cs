using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shot : MonoBehaviour
{
    [SerializeField] GameObject bulletPrefab;
    float power = 10000;
    float speed;
    private void Update()
    {
        //マウスの位置を取得する
        Vector3 mousePos = Input.mousePosition;


        //画面の真ん中を0,0にする
        mousePos.x =mousePos.x- (Screen.width/2);
        mousePos.y = mousePos.y- (Screen.height/2);



        //マウスの方向に回転させる
        Vector3 angle = transform.eulerAngles;

        angle.x = -mousePos.y * speed;
        angle.y = mousePos.x * speed;
        angle.z = 0;
        //左クリックで撃つ
        if (Input.GetMouseButtonDown(0))
        {
            //クリックを押したときの処理
            //弾を生成して
           GameObject bullet = Instantiate(bulletPrefab, transform.transform. position, transform.rotation);
            //弾が前に進むように力を加える
            bullet.GetComponent<Rigidbody>().AddForce(transform.forward * power);
        }
    }
}
