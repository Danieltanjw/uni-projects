/*
 * Done by: Zac Tan
 */
package data_visualisation;

import java.io.File;
import java.io.File;  // Import the File class
import java.io.FileNotFoundException;  // Import this class to handle errors
import java.util.Scanner; // Import the Scanner class to read text files
import java.io.IOException;

import org.jfree.chart.ChartFactory;
import org.jfree.chart.ChartUtilities;
import org.jfree.chart.JFreeChart;
import org.jfree.chart.axis.NumberAxis;
import org.jfree.chart.labels.ItemLabelAnchor;
import org.jfree.chart.labels.ItemLabelPosition;
import org.jfree.chart.labels.StandardCategoryItemLabelGenerator;
import org.jfree.chart.plot.CategoryPlot;
import org.jfree.chart.plot.PlotOrientation;
import org.jfree.chart.renderer.category.CategoryItemRenderer;
import org.jfree.ui.TextAnchor;

public class Chart_average_vaccination_ratio_new_cases{
	private static org.jfree.data.category.DefaultCategoryDataset createRatioDataset(
			float newcase_divide_vaccination_ratio[], String barChartArray[], String country[], int lineCounter) {
	
		org.jfree.data.category.DefaultCategoryDataset dataset = new org.jfree.data.category.DefaultCategoryDataset( );
			int no_Of_BarChart_per_country = 1;
	      for (int i = 0; i < lineCounter; i++) {
	    	  dataset.addValue(newcase_divide_vaccination_ratio[i], barChartArray[0] , country[i]); // display as the 1st bar chart
	      }
	      return dataset;
	   }
	
	public static void main(String[] args) {
		// TODO Auto-generated method stub
		/*
		 * Title of chart
		 */
		String TAG = "Top 5 Countries with the Highest Cases to Vaccination Ratio";
		String chartTitle = TAG;
		/*
		 * Number of bar chart per country
		 */
		String barChartArray[] = {"NewCase/Vaccination Ratio", "Total Case"}; // Number of bar charts per country
		String countriesAsValues[] = new String[54];
		/*
		 * y Axis Label
		 */
		String xAxisLabel = "Country";
		/*
		 * x Axis Label
		 */
		String yAxisLabel = "Ratio";
		/*
		 * Arrays for sorting Bottom 5
		 */
		float NewCaseVaccinationRation[] = new float[54];
		/*
		 * condition for FOR LOOP
		 */
		int lineCounter = 0;
		/*
		 * index of Bottom 5 COUNTRIES
		 */
		int btm5RatioIndex[] = new int[5];
		
		try {
			/*
			 * hard code path of txt file from OUTPUTPATH in driver.java
			 * ingredient for parsing the barchart
			 */
	      File myObj = new File("/home/phamvanvung/2107Project/part-r-00000"); //change path
	      Scanner myReader = new Scanner(myObj);
	      while (myReader.hasNextLine()) {
	    	  /*
	    	   * Read line by line
	    	   */
	        String data = myReader.nextLine();
	        /*
	         * end of text file then break from while loop
	         */
	        if (data != null) {   
	        	/*
	        	 * Txt file is TAB DELIMITED
	        	 */
		        String[] delimitedArray = data.split("\t", 2);
		        /*
		         * First column of txt file
		         */
		        countriesAsValues[lineCounter] = delimitedArray[0];
		        /*
		         * Second column of txt file but because i store ratio_case_density in a string
		         * I split with "_" delimiter
		         */
		        String[] delimitedArrayOf_Ratio_NewCases_Vaccination = delimitedArray[1].split("_");
		        NewCaseVaccinationRation[lineCounter] = Float.parseFloat(delimitedArrayOf_Ratio_NewCases_Vaccination[0]);
		        System.out.println("Country:" + NewCaseVaccinationRation[lineCounter]);
		        System.out.println("Percentage: " + NewCaseVaccinationRation[lineCounter]);
		        /*
		         * Increment the condition for FOR LOOP
		         */
		        lineCounter++;
	        }
	      }
	      myReader.close();
	    } catch (FileNotFoundException e) {
	      System.out.println("An error occurred.");
	      e.printStackTrace();
	    }
		
		/*
		 * initialise top 5 ratio
		 */
		double topBracket5Ratio[] = {NewCaseVaccinationRation[0], NewCaseVaccinationRation[0], NewCaseVaccinationRation[0], NewCaseVaccinationRation[0], NewCaseVaccinationRation[0]};
		
		/*
		 * A way to get bottom 5 ratio and index of the bottom 5 countries
		 */
		for (int i=0; i<lineCounter; i++){
		    if(topBracket5Ratio[0] < NewCaseVaccinationRation[i]){
		    	topBracket5Ratio[0] = NewCaseVaccinationRation[i];
		    	btm5RatioIndex[0] = i;
		    }
		}
		System.out.println("first largests is "+topBracket5Ratio[0]);
		for (int j=0; j<lineCounter; j++){
		    if(NewCaseVaccinationRation[j] < topBracket5Ratio[0] && NewCaseVaccinationRation[j] > topBracket5Ratio[1]){
		    	topBracket5Ratio[1] = NewCaseVaccinationRation[j];
		    	btm5RatioIndex[1] = j;
		    }
		}
		System.out.println("second largest is "+topBracket5Ratio[1]);
		for (int k=0;k<lineCounter; k++){
		    if(NewCaseVaccinationRation[k] < topBracket5Ratio[1] && NewCaseVaccinationRation[k] > topBracket5Ratio[2]){
		    	topBracket5Ratio[2] = NewCaseVaccinationRation[k];
		    	btm5RatioIndex[2] = k;
		    }
		}
		
		System.out.println("third largest is "+topBracket5Ratio[2]);
		for (int l=0;l<lineCounter; l++){
		    if(NewCaseVaccinationRation[l] < topBracket5Ratio[2] && NewCaseVaccinationRation[l] > topBracket5Ratio[3]){
		    	topBracket5Ratio[3] = NewCaseVaccinationRation[l];
		    	btm5RatioIndex[3] = l;
		    }
		}
		
		System.out.println("fourth largest is "+topBracket5Ratio[3]);
		for (int m=0;m<lineCounter; m++){
		    if(NewCaseVaccinationRation[m] < topBracket5Ratio[3] && NewCaseVaccinationRation[m] > topBracket5Ratio[4]){
		    	topBracket5Ratio[4] = NewCaseVaccinationRation[m];
		    	btm5RatioIndex[4] = m;
		    }
		}
		System.out.println("fifth largest is "+topBracket5Ratio[4]);
		
		/*
		 * Derive the bottom 5 country name, pop density, total cases
		 */
		String newBtm5Countries[] = {countriesAsValues[btm5RatioIndex[0]],countriesAsValues[btm5RatioIndex[1]],countriesAsValues[btm5RatioIndex[2]],countriesAsValues[btm5RatioIndex[3]],countriesAsValues[btm5RatioIndex[4]]};
		float vaccinationRatio_Of_Top5Ratio[] = {NewCaseVaccinationRation[btm5RatioIndex[0]],NewCaseVaccinationRation[btm5RatioIndex[1]],NewCaseVaccinationRation[btm5RatioIndex[2]],NewCaseVaccinationRation[btm5RatioIndex[3]],NewCaseVaccinationRation[btm5RatioIndex[4]]};
		
		/*
		 * Populate bar chart with title, y axis and x axis, 
		 * dataset (consisting of ratio, density, total case, barchartarray meaning 3 types of bar chart per country, 
		 * country names, and 5 meaning top 5)
		 */
		//double[], double[], int[], string[], string[]
		JFreeChart newCase_Vaccination_ratio_lineChart = ChartFactory.createBarChart(
		         chartTitle,
		         yAxisLabel, xAxisLabel,
		         createRatioDataset(vaccinationRatio_Of_Top5Ratio, barChartArray, newBtm5Countries, 5),
		         PlotOrientation.VERTICAL,
		         true,true,false);
		
		/*
		 * To put the values on top the bar chart
		 * COPY and PASTE WILL DO
		 */
		
		CategoryItemRenderer renderer = ((CategoryPlot)newCase_Vaccination_ratio_lineChart.getPlot()).getRenderer();

        renderer.setBaseItemLabelGenerator(new StandardCategoryItemLabelGenerator());
        renderer.setBaseItemLabelsVisible(true);
        ItemLabelPosition position = new ItemLabelPosition(ItemLabelAnchor.OUTSIDE12, 
                TextAnchor.TOP_CENTER);
        renderer.setBasePositiveItemLabelPosition(position);
        
        /*
         * If you want to narrow the yaxis to make the y values readable
         */
        
/*		CategoryPlot plot = (CategoryPlot) totalCase_popDensity_ratio_lineChart.getPlot();
		NumberAxis rangeAxis = (NumberAxis) plot.getRangeAxis();
		rangeAxis.setRange(topBracket5Ratio[4]-100, topBracket5Ratio[0]);*/
		
        /*
         * If you are a 1920x1080 reso, this will be around 70% of your screen
         */
        
		int width = 1920;    /* Width of the image */          
		int height = 1080;   /* Height of the image */   
		
		/*
		 * Meaningful name for your chart in PNG
		 * found in /home/git/2107-team5/covidDatasetStatistics
		 */
		
		File lineChartFileObj = new File( "top5_newcase_vaccination_ratio_pie_chart.png" );                        
		try {
			ChartUtilities.saveChartAsPNG( lineChartFileObj, newCase_Vaccination_ratio_lineChart, width, height);
		} catch (IOException e) {
			// TODO Auto-generated catch block
			e.printStackTrace();
		}
		
	}

}