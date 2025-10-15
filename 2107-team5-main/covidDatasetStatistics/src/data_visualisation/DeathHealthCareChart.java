/*
 * Done by: Yvette
 */
package data_visualisation;

import java.awt.Font;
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

public class DeathHealthCareChart{
	private static org.jfree.data.category.DefaultCategoryDataset createRatioDataset(
			float totalDeathtotalCaseRation[], float[] totaldeath_Of_Top5Ratio, float[] totalCase_Of_Top5Ratio, int healthcareRanking[], String barChartArray[], String country[], int lineCounter) {
		org.jfree.data.category.DefaultCategoryDataset dataset = new org.jfree.data.category.DefaultCategoryDataset( );
			int no_Of_BarChart_per_country = 4;
	      for (int i = 0; i < lineCounter; i++) {
	    	  dataset.addValue(totalDeathtotalCaseRation[i], barChartArray[0] , country[i]); // display ratio aka my analysis as the 1st bar chart
	    	  dataset.addValue(totaldeath_Of_Top5Ratio[i], barChartArray[1] , country[i]); // display total case as 2nd bar chart
	    	  dataset.addValue(totalCase_Of_Top5Ratio[i], barChartArray[2] , country[i]); // display pop density as 3rd bar chart
	    	  dataset.addValue(healthcareRanking[i], barChartArray[3] , country[i]); // display pop density as 4th bar chart
	      }
	      return dataset;
	   }
	
	public static void main(String[] args) {
		// TODO Auto-generated method stub
		/*
		 * Title of chart
		 */
		String TAG = "TOP 5 Percentage of Total Death over Total Cases in comparison to the Country's Healthcare Ranking";
		String chartTitle = TAG;
		/*
		 * Number of bar chart per country
		 */
		String barChartArray[] = {"TotalDeath/TotalCase Percentage", "Total Case (in 10,000)", "Total Death (in 10,000)", "Healthcare Ranking"}; // Number of bar charts per country
		String countriesAsValues[] = new String[54];
		/*
		 * y Axis Label
		 */
		String yAxisLabel = "Country";
		/*
		 * x Axis Label
		 */
		String xAxisLabel = "Number";
		/*
		 * Arrays for sorting Top 5
		 */
		float totalDeathtotalCaseRation[] = new float[54];
		float totaldeathcount[] = new float[54];
		float totalCasecount[] = new float[54];
		int healthcareRanking[] = new int[54];
		/*
		 * condition for FOR LOOP
		 */
		int lineCounter = 0;
		/*
		 * index of TOP 5 COUNTRIES
		 */
		int top5RatioIndex[] = new int[5];
		
		try {
			/*
			 * hard code path of txt file from OUTPUTPATH in driver.java
			 * ingredient for parsing the barchart
			 */
	      File myObj = new File("/home/phamvanvung/covidoutput/part-r-00000"); //change path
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
		        String[] delimitedArrayOf_Ratio_TotalDeath_TotalCases = delimitedArray[1].split("_");
		        totalDeathtotalCaseRation[lineCounter] = Float.parseFloat(delimitedArrayOf_Ratio_TotalDeath_TotalCases[0]);
		        totalCasecount[lineCounter] = Float.parseFloat(delimitedArrayOf_Ratio_TotalDeath_TotalCases[1]);
		        totaldeathcount[lineCounter] = Float.parseFloat(delimitedArrayOf_Ratio_TotalDeath_TotalCases[2]);
		        healthcareRanking[lineCounter] = Integer.parseInt(delimitedArrayOf_Ratio_TotalDeath_TotalCases[3]);
		        System.out.println("Country:" + totalDeathtotalCaseRation[lineCounter]);
		        System.out.println("Percentage: " + totalDeathtotalCaseRation[lineCounter]);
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
		double topBracket5Ratio[] = {totalDeathtotalCaseRation[0], totalDeathtotalCaseRation[0], totalDeathtotalCaseRation[0], totalDeathtotalCaseRation[0], totalDeathtotalCaseRation[0]};
		//double lowerBracket5Ratio[] = {totalDeathtotalCaseRation[0], totalDeathtotalCaseRation[0], totalDeathtotalCaseRation[0], totalDeathtotalCaseRation[0], totalDeathtotalCaseRation[0]};
		
		/*
		 * A way to get top 5 ratio and index of the top 5 countries
		 */
		for (int i=0; i<lineCounter; i++){
		    if(topBracket5Ratio[0] < totalDeathtotalCaseRation[i]){
		    	topBracket5Ratio[0] = totalDeathtotalCaseRation[i];
		    	top5RatioIndex[0] = i;
		    }
		}
		System.out.println("first largest is "+topBracket5Ratio[0]);
		for (int j=0; j<lineCounter; j++){
		    if(totalDeathtotalCaseRation[j] < topBracket5Ratio[0] && totalDeathtotalCaseRation[j] > topBracket5Ratio[1]){
		    	topBracket5Ratio[1] = totalDeathtotalCaseRation[j];
		    	top5RatioIndex[1] = j;
		    }
		}
		System.out.println("second largest is "+topBracket5Ratio[1]);
		for (int k=0;k<lineCounter; k++){
		    if(totalDeathtotalCaseRation[k]<topBracket5Ratio[1] && totalDeathtotalCaseRation[k]>topBracket5Ratio[2]){
		    	topBracket5Ratio[2] = totalDeathtotalCaseRation[k];
		    	top5RatioIndex[2] = k;
		    }
		}
		
		System.out.println("third largest is "+topBracket5Ratio[2]);
		for (int l=0;l<lineCounter; l++){
		    if(totalDeathtotalCaseRation[l]<topBracket5Ratio[2] && totalDeathtotalCaseRation[l]>topBracket5Ratio[3]){
		    	topBracket5Ratio[3] = totalDeathtotalCaseRation[l];
		    	top5RatioIndex[3] = l;
		    }
		}
		
		System.out.println("fourth largest is "+topBracket5Ratio[3]);
		for (int m=0;m<lineCounter; m++){
		    if(totalDeathtotalCaseRation[m]<topBracket5Ratio[3] && totalDeathtotalCaseRation[m]>topBracket5Ratio[4]){
		    	topBracket5Ratio[4] = totalDeathtotalCaseRation[m];
		    	top5RatioIndex[4] = m;
		    }
		}
		System.out.println("fifth largest is "+topBracket5Ratio[4]);
		
		/*
		 * Derive the top 5 country name, pop density, total cases
		 */
		String newTop5Countries[] = {countriesAsValues[top5RatioIndex[0]],countriesAsValues[top5RatioIndex[1]],countriesAsValues[top5RatioIndex[2]],countriesAsValues[top5RatioIndex[3]],countriesAsValues[top5RatioIndex[4]]};
		float percentagedeath_Of_Top5Ratio[] = {totalDeathtotalCaseRation[top5RatioIndex[0]],totalDeathtotalCaseRation[top5RatioIndex[1]],totalDeathtotalCaseRation[top5RatioIndex[2]],totalDeathtotalCaseRation[top5RatioIndex[3]],totalDeathtotalCaseRation[top5RatioIndex[4]]};
		float totaldeath_Of_Top5Ratio[] = {totaldeathcount[top5RatioIndex[0]],totaldeathcount[top5RatioIndex[1]],totaldeathcount[top5RatioIndex[2]],totaldeathcount[top5RatioIndex[3]],totaldeathcount[top5RatioIndex[4]]};
		float totalCase_Of_Top5Ratio[] = {totalCasecount[top5RatioIndex[0]],totalCasecount[top5RatioIndex[1]],totalCasecount[top5RatioIndex[2]],totalCasecount[top5RatioIndex[3]],totalCasecount[top5RatioIndex[4]]};
		int healthcareranking_Of_Top5Ratio[] = {healthcareRanking[top5RatioIndex[0]],healthcareRanking[top5RatioIndex[1]],healthcareRanking[top5RatioIndex[2]],healthcareRanking[top5RatioIndex[3]],healthcareRanking[top5RatioIndex[4]]};
		
		/*
		 * Populate bar chart with title, y axis and x axis, 
		 * dataset (consisting of ratio, density, total case, barchartarray meaning 3 types of bar chart per country, 
		 * country names, and 5 meaning top 5)
		 */
		//double[], double[], int[], string[], string[]
		JFreeChart totaldeath_totalCase_ratio_lineChart = ChartFactory.createBarChart(
		         chartTitle,
		         yAxisLabel, xAxisLabel,
		         createRatioDataset(percentagedeath_Of_Top5Ratio, totaldeath_Of_Top5Ratio, totalCase_Of_Top5Ratio, healthcareranking_Of_Top5Ratio, barChartArray, newTop5Countries, 5),
		         PlotOrientation.VERTICAL,
		         true,true,false);
		
		CategoryPlot plot = totaldeath_totalCase_ratio_lineChart.getCategoryPlot();
		Font font3 = new Font("Roboto", Font.PLAIN, 25); 
		plot.getDomainAxis().setLabelFont(font3);
		plot.getRangeAxis().setLabelFont(font3);
		plot.getRangeAxis().setTickLabelFont(font3);
		
		/*
		 * To put the values on top the bar chart
		 * COPY and PASTE WILL DO
		 */
		
		CategoryItemRenderer renderer = ((CategoryPlot)totaldeath_totalCase_ratio_lineChart.getPlot()).getRenderer();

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
		
		File lineChartFileObj = new File( "top5_totaldeath_totalCase_ratio_pie_chart.png" );                        
		try {
			ChartUtilities.saveChartAsPNG( lineChartFileObj, totaldeath_totalCase_ratio_lineChart, width, height);
		} catch (IOException e) {
			// TODO Auto-generated catch block
			e.printStackTrace();
		}
		
	}

}