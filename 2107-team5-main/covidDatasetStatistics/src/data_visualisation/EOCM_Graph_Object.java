/*
 * Done by: Daniel Tan
 */
package data_visualisation;

import java.util.Comparator;

public class EOCM_Graph_Object{
    String country;
    double stringency;
    int population;
    int totalcases;
    double percentage;
   
    public String getCountry() {
        return country;
    }
    public void setCountry(String country) {
        this.country = country;
    }
    public double getStringency() {
        return stringency;
    }
    public void setStringency(double stringency) {
        this.stringency = stringency;
    }
    public int getPopulation() {
        return population;
    }
    public void setPopulation(int population) {
        this.population = population;
    }
    public double getPercentage() {
        return percentage;
    }
    public void setPercentage(double percentage) {
        this.percentage = percentage;
    }
    public int getTotalcases() {
        return totalcases;
    }
    public void setTotalcases(int totalcases) {
        this.totalcases = totalcases;
    }

    public EOCM_Graph_Object(String country, double stringency, double percentage, int population, int totalcases) {
	super();
	this.country = country;
	this.stringency = stringency;
	this.population = population;
	this.percentage = percentage;
	this.totalcases = totalcases;
    }
    public EOCM_Graph_Object() {
	super();
	// TODO Auto-generated constructor stub
    }
    
    public static Comparator<EOCM_Graph_Object> stringencyOrderAsc = new Comparator<EOCM_Graph_Object>() {

	public int compare(EOCM_Graph_Object s1, EOCM_Graph_Object s2) {

	   double rollno1 = s1.getStringency();
	   double rollno2 = s2.getStringency();

	   /*For ascending order*/
	   return Double.compare(rollno1, rollno2);

	   /*For descending order*/
	   //rollno2-rollno1;
   }};
   
   public static Comparator<EOCM_Graph_Object> stringencyOrderDes = new Comparator<EOCM_Graph_Object>() {

	public int compare(EOCM_Graph_Object s1, EOCM_Graph_Object s2) {

	   double rollno1 = s1.getStringency();
	   double rollno2 = s2.getStringency();

	   /*For ascending order*/
	   return Double.compare(rollno2, rollno1);

	   /*For descending order*/
	   //rollno2-rollno1;
  }};
}
