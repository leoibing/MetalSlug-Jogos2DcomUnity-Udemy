using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class DOTWEEN_EX1 : MonoBehaviour {


	public RectTransform imagemRect = null;
	public Image imagemSr = null;
	//private Image img;
	//private Text txt;

	[SerializeField]
	private float velF,velS;
	[SerializeField]
	private bool fade, scale;



	// Use this for initialization
	void Start () {

		//img = GetComponent<Image>();

		//txt = GetComponent<Text>();

		//Efeitos
		//img.DoColor(Color.green, 5);
		//img.DOFade(0, 30);
		//img.DOFillAmount (0, 35); //imagem Filled

		//txt.DOText("<i>Oi</i>", 5, true, ScrambleMode.Numerals, null);

	}
	
	// Update is called once per frame
	void Update () {
		
		AnimacaoScala (velF,velS,fade,scale);
	}

	void AnimacaoScala(float velf, float vels, bool fade, bool scale)
	{
		if(scale)
		{
			if(imagemRect.localScale.x == 1)
			{
				imagemRect.DOScale (new Vector3 (1.2f, 1.2f, 1.2f), velS);
			}
			else if(imagemRect.localScale.x == 1.2f)
			{
				imagemRect.DOScale (new Vector3 (1f, 1f, 1f), velS);
			}
		}

		if(fade)
		{
			if(imagemSr.color.a == 1)
			{
				imagemSr.DOFade(0,velF);
			}
			else if(imagemSr.color.a == 0)
			{
				imagemSr.DOFade(1,velF);
			}
		}
	

	}


}
